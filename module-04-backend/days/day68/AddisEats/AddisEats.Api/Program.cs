using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;
using AddisEats.Api.Authorization;
using AddisEats.Api.Events;
using AddisEats.Api.Hubs;
using AddisEats.Api.Models;
using AddisEats.Api.Notifications;
using AddisEats.Api.Services;
using AddisEats.Api.Storage;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;


using AddisEats.Api.Jobs;
using System.Net.Http.Headers;
using AddisEats.Api.Ai;

var builder = WebApplication.CreateBuilder(args);

// 1. Kestrel hardening: remove Server header + 2 MB global body cap
builder.WebHost.ConfigureKestrel(o =>
{
    o.AddServerHeader = false;
    o.Limits.MaxRequestBodySize = 2 * 1024 * 1024;
});

// 2. Fail fast if signing key is missing from user-secrets / environment variables
var jwtSigningKey = builder.Configuration["Jwt:SigningKey"]
    ?? throw new InvalidOperationException("Jwt:SigningKey is missing. Configure via user-secrets or environment variables.");

builder.Services.AddSingleton<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();
builder.Services.AddSingleton<InMemoryStore>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Raise ShutdownTimeout deliberately so in-flight slow provider calls can finish cleanly
builder.Services.Configure<HostOptions>(o =>
    o.ShutdownTimeout = TimeSpan.FromSeconds(30));

// Thread-safe singleton metrics counter (Exercise 6)
builder.Services.AddSingleton<RequestMetrics>();

// Bounded singleton Channel<IDomainEvent>(1000) + IEventBus
builder.Services.AddSingleton<BoundedEventQueue>();
builder.Services.AddSingleton<IEventBus>(sp => sp.GetRequiredService<BoundedEventQueue>());

// Background workers (every BackgroundService uses IServiceScopeFactory, never scoped constructor params)
builder.Services.AddHostedService<NotificationWorker>();
builder.Services.AddHostedService<OrphanedFileSweeper>();
builder.Services.AddHostedService<DailyDigestJob>();

builder.Services.AddMemoryCache();
builder.Services.AddScoped<ComplaintClassificationHandler>();

var aiEnabled = builder.Configuration.GetValue<bool>("Ai:Enabled", true);
var useFakeAi = builder.Configuration.GetValue<bool>("Ai:UseFakeClient", true);

if (!aiEnabled)
{
    builder.Services.AddScoped<IAiClient, DisabledAiClient>();
}
else if (useFakeAi)
{
    builder.Services.AddScoped<IAiClient, FakeAiClient>();
}
else
{
    var aiBaseUrl = builder.Configuration["Ai:BaseUrl"] ?? "https://api.openai.com";
    var aiApiKey = builder.Configuration["Ai:ApiKey"]
        ?? throw new InvalidOperationException("Ai:ApiKey is missing. Configure via user-secrets or environment variables.");

    builder.Services.AddHttpClient<IAiClient, HostedAiClient>(c =>
    {
        c.BaseAddress = new Uri(aiBaseUrl);
        c.Timeout = TimeSpan.FromSeconds(10); // explicit 10s timeout — never 100s default
        c.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", aiApiKey);
    });
}
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Addis Eats API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT token"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// 3. Configuration-driven CORS (with SignalR negotiate headers)
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AddisEatsCors", policy =>
    {
        if (allowedOrigins.Length > 0)
        {
            policy.WithOrigins(allowedOrigins)
                  .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE")
                  .WithHeaders("Authorization", "Content-Type", "X-Requested-With", "X-SignalR-User-Agent")
                  .AllowCredentials();
        }
    });
});

// 4. JWT Authentication (query-string token accepted ONLY for /hubs)
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSigningKey))
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = ctx =>
            {
                var token = ctx.Request.Query["access_token"];
                if (!string.IsNullOrEmpty(token) &&
                    ctx.HttpContext.Request.Path.StartsWithSegments("/hubs"))
                {
                    ctx.Token = token;
                }
                return Task.CompletedTask;
            }
        };
    });

// 5. Authorization policies & resource handlers
builder.Services.AddAuthorization(o =>
{
    o.AddPolicy("VerifiedRestaurant", p => p
        .RequireRole("Restaurant")
        .RequireClaim("verified", "true"));

    o.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

builder.Services.AddSingleton<IAuthorizationHandler, OrderOwnerHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, OrderRestaurantHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, OrderCourierHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, RestaurantOwnerHandler>();

// 6. File storage & photo validation (Day 64)
builder.Services.AddScoped<IFileStorage, LocalFileStorage>();
builder.Services.AddScoped<PhotoService>();

// 7. Notifications & decoupled event bus (Day 65)
builder.Services.AddSingleton<TemplateRenderer>();
builder.Services.AddScoped<IEmailSender, FileEmailSender>();
builder.Services.AddScoped<ISmsSender, FileSmsSender>();
builder.Services.AddScoped<INotificationChannel, EmailChannel>();
builder.Services.AddScoped<INotificationChannel, SmsChannel>();
builder.Services.AddScoped<NotificationDispatcher>();
builder.Services.AddScoped<OrderNotificationHandlers>();
builder.Services.AddScoped<OrderService>();

builder.Services.AddSingleton<InMemoryEventBus>();
builder.Services.AddSingleton<IEventBus>(sp => sp.GetRequiredService<InMemoryEventBus>());
builder.Services.AddHostedService(sp => sp.GetRequiredService<InMemoryEventBus>());

// 8. SignalR real-time hub & notifier (Day 66)
builder.Services.AddSignalR();
builder.Services.AddScoped<OrderNotifier>();

// 9. Rate limiting with Retry-After header & subject partitioning
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    o.OnRejected = async (context, ct) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
        {
            context.HttpContext.Response.Headers.RetryAfter =
                ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString();
        }
        else
        {
            context.HttpContext.Response.Headers.RetryAfter = "60";
        }

        await context.HttpContext.Response.WriteAsJsonAsync(new
        {
            title = "Too many requests.",
            status = 429,
            traceId = context.HttpContext.TraceIdentifier
        }, ct);
    };

    o.AddPolicy("auth", context => RateLimitPartition.GetFixedWindowLimiter(
        partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown-ip",
        factory: _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 5,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        }));

    o.AddPolicy("orders", context => RateLimitPartition.GetFixedWindowLimiter(
        partitionKey: context.User.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? context.Connection.RemoteIpAddress?.ToString()
                      ?? "anonymous",
        factory: _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 10,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        }));

    o.AddPolicy("reads", context => RateLimitPartition.GetFixedWindowLimiter(
        partitionKey: context.User.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? context.Connection.RemoteIpAddress?.ToString()
                      ?? "anonymous",
        factory: _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 100,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        }));
});

var app = builder.Build();

// 10. Global safe error handler (preserves 413/400 status codes, never leaks stack traces)
app.UseExceptionHandler(errApp =>
{
    errApp.Run(async context =>
    {
        var feature = context.Features.Get<IExceptionHandlerFeature>();
        if (feature?.Error is BadHttpRequestException badReq)
        {
            context.Response.StatusCode = badReq.StatusCode;
            var isTooLarge = badReq.StatusCode == StatusCodes.Status413PayloadTooLarge;
            await context.Response.WriteAsJsonAsync(new
            {
                code = isTooLarge ? "FILE_TOO_LARGE" : "BAD_REQUEST",
                title = isTooLarge ? "Maximum upload size exceeded." : "Bad request.",
                status = badReq.StatusCode,
                traceId = context.TraceIdentifier
            });
            return;
        }

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await context.Response.WriteAsJsonAsync(new
        {
            title = "An unexpected error occurred.",
            status = 500,
            traceId = context.TraceIdentifier
        });
    });
});

// 11. HTTPS redirection & production HSTS
app.UseHttpsRedirection();
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

// 12. Security headers middleware (set before next())
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "no-referrer";
    context.Response.Headers["Content-Security-Policy"] = "default-src 'none'";
    context.Response.Headers.Remove("Server");
    context.Response.Headers.Remove("X-Powered-By");
    await next();
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 13. Strict middleware order: CORS -> Authentication -> RateLimiter -> Authorization
app.UseCors("AddisEatsCors");
app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }))
   .AllowAnonymous();

app.MapControllers();
app.MapHub<OrderHub>(HubConstants.OrdersHubRoute);

app.Run();