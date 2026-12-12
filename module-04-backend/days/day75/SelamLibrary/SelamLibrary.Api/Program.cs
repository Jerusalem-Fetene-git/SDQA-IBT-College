using System.Reflection;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SelamLibrary.Api.Authorization;
using SelamLibrary.Api.Common;
using SelamLibrary.Api.Domain;
using SelamLibrary.Api.Infrastructure;
using SelamLibrary.Api.Middleware;
using SelamLibrary.Api.Repositories;
using SelamLibrary.Api.Repositories.InMemory;
using SelamLibrary.Api.Services;
using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

// Day 70: Catch captive dependencies and missing DI registrations at startup
builder.Host.UseDefaultServiceProvider(o =>
{
    o.ValidateScopes = true;
    o.ValidateOnBuild = true;
});

// Day 74: Quiet framework logs, debug our own namespace, enrich every line with CorrelationId
builder.Host.UseSerilog((_, _, cfg) => cfg
    .MinimumLevel.Debug()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
    .MinimumLevel.Override("System", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console(outputTemplate:
        "[{Timestamp:HH:mm:ss} {Level:u3}] ({CorrelationId}) {Message:lj}{NewLine}{Exception}"));

// Day 70: Fail at startup if configuration keys are missing or invalid
builder.Services.AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection("Jwt"))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<FeatureOptions>()
    .Bind(builder.Configuration.GetSection("Features"))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<SmtpOptions>()
    .Bind(builder.Configuration.GetSection("Smtp"))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<RateLimitOptions>()
    .Bind(builder.Configuration.GetSection("RateLimits"))
    .ValidateDataAnnotations()
    .ValidateOnStart();

// Day 73: Request size limit
builder.WebHost.ConfigureKestrel(o =>
{
    o.AddServerHeader = false;
    o.Limits.MaxRequestBodySize = 64 * 1024; // 64 KB cap
});

// Controllers + Enum as strings + uniform ValidationProblemDetails with code & traceId
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
    .ConfigureApiBehaviorOptions(o =>
    {
        o.InvalidModelStateResponseFactory = ctx =>
        {
            var problem = new ValidationProblemDetails(ctx.ModelState)
            {
                Title = Errors.ValidationFailed.Message,
                Status = Errors.ValidationFailed.Status,
                Extensions =
                {
                    ["code"] = Errors.ValidationFailed.Code,
                    ["traceId"] = ctx.HttpContext.TraceIdentifier
                }
            };
            return new BadRequestObjectResult(problem);
        };
    });

// CORS from configuration
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(o =>
{
    o.AddDefaultPolicy(p => p
        .WithOrigins(allowedOrigins)
        .AllowAnyHeader()
        .AllowAnyMethod());
});

// Rate limiting (login + writes) with Retry-After
var rateCfg = builder.Configuration.GetSection("RateLimits").Get<RateLimitOptions>() ?? new RateLimitOptions();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (ctx, ct) =>
    {
        ctx.HttpContext.Response.Headers.RetryAfter = rateCfg.LoginWindowSeconds.ToString();
        await ctx.HttpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Title = Errors.RateLimited.Message,
            Status = Errors.RateLimited.Status,
            Extensions =
            {
                ["code"] = Errors.RateLimited.Code,
                ["traceId"] = ctx.HttpContext.TraceIdentifier
            }
        }, ct);
    };

    options.AddPolicy("login", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = rateCfg.LoginPermitLimit,
                Window = TimeSpan.FromSeconds(rateCfg.LoginWindowSeconds),
                QueueLimit = 0
            }));

    options.AddPolicy("writes", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = rateCfg.WritePermitLimit,
                Window = TimeSpan.FromSeconds(rateCfg.WriteWindowSeconds),
                QueueLimit = 0
            }));
});

// Authentication (JWT Bearer)
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtOptions>>((jwtOpts, cfg) =>
    {
        var opts = cfg.Value;
        jwtOpts.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = opts.Issuer,
            ValidateAudience = true,
            ValidAudience = opts.Audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(opts.SigningKey))
        };
    });

// Authorization + FallbackPolicy + resource handlers
builder.Services.AddAuthorization(o =>
{
    o.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});
builder.Services.AddSingleton<IAuthorizationMiddlewareResultHandler, ApiAuthorizationMiddlewareResultHandler>();
builder.Services.AddScoped<IAuthorizationHandler, MemberOwnsLoanHandler>();
builder.Services.AddScoped<IAuthorizationHandler, LibrarianLoanHandler>();

// Repositories: Singletons for in-memory persistence across requests (Module 5 replaces with Scoped EF Core)
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddSingleton<IUserRepository, InMemoryUserRepository>();
builder.Services.AddSingleton<IBranchRepository, InMemoryBranchRepository>();
builder.Services.AddSingleton<IBookRepository, InMemoryBookRepository>();
builder.Services.AddSingleton<ILoanRepository, InMemoryLoanRepository>();
builder.Services.AddSingleton<IRefreshTokenRepository, InMemoryRefreshTokenRepository>();

// Services: Scoped
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<ILoanService, LoanService>();

// Infrastructure: Feature flag chooses fake vs real notifier; background queue + worker
if (builder.Configuration.GetValue<bool>("Features:Notifications"))
    builder.Services.AddScoped<ILoanNotifier, SmtpLoanNotifier>();
else
    builder.Services.AddScoped<ILoanNotifier, FileLoanNotifier>();

builder.Services.AddSingleton<JobQueue>();
builder.Services.AddHostedService<NotificationWorker>();

// Health checks (only hard dependencies in readiness)
builder.Services.AddHealthChecks()
    .AddCheck<StoreHealthCheck>("store", tags: ["ready"]);

// Swagger: OpenApiInfo + XML comments + Bearer Authorize button
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Selam Library API",
        Version = "v1",
        Description = "REST API for Selam Public Library branches in Addis Ababa. Supports catalogue search, JWT authentication with refresh rotation, and atomic book loan management."
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        o.IncludeXmlComments(xmlPath);

    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Paste your JWT access token (without 'Bearer ' prefix)."
    });

    o.AddSecurityRequirement(new OpenApiSecurityRequirement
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

var app = builder.Build();

// Day 70 Slide 11: Exact verified middleware pipeline order
app.UseMiddleware<ExceptionHandlingMiddleware>();  // 1. catches everything below
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();                                 // 2. production only
}
app.UseHttpsRedirection();                         // 3.
app.UseMiddleware<SecurityHeadersMiddleware>();    // 4. security headers
app.UseMiddleware<CorrelationIdMiddleware>();      // 5. correlation id BEFORE logging
app.UseSerilogRequestLogging();                    // 6. one structured log line per request
app.UseRouting();                                  // 7.
app.UseCors();                                     // 8. BEFORE authentication
app.UseRateLimiter();                              // 9.
app.UseAuthentication();                           // 10. who are you
app.UseAuthorization();                            // 11. may you

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

// Liveness & Readiness without exposing sensitive details
app.MapHealthChecks("/api/v1/health/live", new HealthCheckOptions
{
    Predicate = _ => false
}).AllowAnonymous();

app.MapHealthChecks("/api/v1/health/ready", new HealthCheckOptions
{
    Predicate = c => c.Tags.Contains("ready")
}).AllowAnonymous();

app.Run();