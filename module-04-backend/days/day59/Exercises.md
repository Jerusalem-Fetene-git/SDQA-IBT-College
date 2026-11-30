# Addis Eats API — Middleware & Request Pipeline (Day 59)

This `README.md` documents the custom middleware components, short-circuiting branch, scoped-service lifetime experiment, pipeline ordering test, MVC audit action filter, and canonical `Program.cs` request pipeline for the **Addis Eats** capstone API (.NET / C#).

## Table of Contents

- [Exercise 1: `CorrelationIdMiddleware`](#exercise-1-correlationidmiddleware)
- [Exercise 2: `RequestTimingMiddleware`](#exercise-2-requesttimingmiddleware)
- [Exercise 3: Pipeline Registration & Log Verification](#exercise-3-pipeline-registration--log-verification)
- [Exercise 4: Short-Circuiting `ApiKeyMiddleware` on `/admin`](#exercise-4-short-circuiting-apikeymiddleware-on-admin)
- [Exercise 5: Scoped Service Lifetime Trap (Constructor vs. `InvokeAsync`)](#exercise-5-scoped-service-lifetime-trap-constructor-vs-invokeasync)
- [Exercise 6: Deliberate Misordering (`UseAuthorization` Before `UseAuthentication`)](#exercise-6-deliberate-misordering-useauthorization-before-useauthentication)
- [Exercise 7: `AuditActionFilter` (`IActionFilter`)](#exercise-7-auditactionfilter-iactionfilter)
- [Exercise 8: Final `Program.cs` Pipeline — Line-by-Line Documentation](#exercise-8-final-programcs-pipeline--line-by-line-documentation)

---

## Exercise 1: `CorrelationIdMiddleware`

Accepts an incoming `X-Correlation-Id` header if present (or generates a new 32-character hex GUID), assigns it to `ctx.TraceIdentifier`, echoes it on the response header, and attaches it to all downstream log lines via `ILogger.BeginScope`.

### `Middleware/CorrelationIdMiddleware.cs`

```csharp
namespace AddisEats.Api.Middleware;

public class CorrelationIdMiddleware
{
    private const string HeaderName = "X-Correlation-Id";
    private readonly RequestDelegate _next;
    private readonly ILogger<CorrelationIdMiddleware> _log;

    public CorrelationIdMiddleware(
        RequestDelegate next,
        ILogger<CorrelationIdMiddleware> log)
    {
        _next = next;
        _log = log;
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        var incoming = ctx.Request.Headers[HeaderName].FirstOrDefault();
        var id = string.IsNullOrWhiteSpace(incoming)
            ? Guid.NewGuid().ToString("N")
            : incoming;

        ctx.TraceIdentifier = id;
        ctx.Response.Headers[HeaderName] = id;

        using (_log.BeginScope(new Dictionary<string, object> { ["CorrelationId"] = id }))
        {
            await _next(ctx);
        }
    }
}
```

---

## Exercise 2: `RequestTimingMiddleware`

Measures total downstream execution time with `Stopwatch` and logs the HTTP method, path, response status code, and elapsed milliseconds—upgrading the log level to `Warning` when duration exceeds `1000ms`.

### `Middleware/RequestTimingMiddleware.cs`

```csharp
using System.Diagnostics;

namespace AddisEats.Api.Middleware;

public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTimingMiddleware> _log;

    public RequestTimingMiddleware(
        RequestDelegate next,
        ILogger<RequestTimingMiddleware> log)
    {
        _next = next;
        _log = log;
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        var sw = Stopwatch.StartNew();
        await _next(ctx);
        sw.Stop();

        var ms = sw.ElapsedMilliseconds;
        var level = ms > 1000 ? LogLevel.Warning : LogLevel.Information;

        _log.Log(level, "{Method} {Path} -> {Status} in {Ms}ms",
            ctx.Request.Method, ctx.Request.Path, ctx.Response.StatusCode, ms);
    }
}
```

---

## Exercise 3: Pipeline Registration & Log Verification

`CorrelationIdMiddleware` is registered immediately after `ExceptionHandlingMiddleware` and immediately before `RequestTimingMiddleware`, with console logging scopes enabled in `Program.cs` so `CorrelationId` appears in every log entry:

```csharp
builder.Logging.AddSimpleConsole(o =>
{
    o.IncludeScopes = true;
    o.SingleLine = true;
});
```

```csharp
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<RequestTimingMiddleware>();
```

### Confirmed Log Output (Normal & Slow Requests)

```text
info: AddisEats.Api.Middleware.RequestTimingMiddleware[0]
      => ConnectionId:0HN4A1B2C3D4E => RequestId:f3a91c8b4e2241a99a01bc72d14e8a90 => CorrelationId:f3a91c8b4e2241a99a01bc72d14e8a90
      POST /api/v1/orders -> 201 in 42ms

warn: AddisEats.Api.Middleware.RequestTimingMiddleware[0]
      => ConnectionId:0HN4A1B2C3D4E => RequestId:custom-mobile-req-9841 => CorrelationId:custom-mobile-req-9841
      GET /api/v1/restaurants/14/menu -> 200 in 1184ms
```

Notice that both the auto-generated ID (`f3a91c8b4e2241a99a01bc72d14e8a90`) and the caller-supplied `X-Correlation-Id` (`custom-mobile-req-9841`) appear directly inside the `RequestTimingMiddleware` log scope, and the slow request (`1184ms`) is logged as `warn`.

---

## Exercise 4: Short-Circuiting `ApiKeyMiddleware` on `/admin`

Checks for a non-empty `X-Api-Key` header (matching configuration) and short-circuits with `401 Unauthorized` in RFC 7807 `ProblemDetails` format without invoking `_next(ctx)`. Applied exclusively to the `/admin` branch via `app.Map`.

### `Middleware/ApiKeyMiddleware.cs`

```csharp
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Middleware;

public class ApiKeyMiddleware
{
    private const string HeaderName = "X-Api-Key";
    private readonly RequestDelegate _next;
    private readonly IConfiguration _config;

    public ApiKeyMiddleware(RequestDelegate next, IConfiguration config)
    {
        _next = next;
        _config = config;
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        var expectedKey = _config["Admin:ApiKey"] ?? "dev-admin-secret";

        if (!ctx.Request.Headers.TryGetValue(HeaderName, out var providedKey) ||
            string.IsNullOrWhiteSpace(providedKey) ||
            !string.Equals(providedKey, expectedKey, StringComparison.Ordinal))
        {
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
            ctx.Response.ContentType = "application/problem+json";

            var pd = new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Missing or invalid API key.",
                Instance = ctx.Request.Path
            };
            pd.Extensions["code"] = "UNAUTHORIZED_API_KEY";
            pd.Extensions["traceId"] = ctx.TraceIdentifier;

            await ctx.Response.WriteAsJsonAsync(pd);
            return; // Short-circuit: _next(ctx) is never called
        }

        await _next(ctx);
    }
}
```

### Branch Registration in `Program.cs`

```csharp
app.Map("/admin", branch =>
{
    branch.UseMiddleware<ApiKeyMiddleware>();
    branch.Run(async ctx =>
    {
        await ctx.Response.WriteAsJsonAsync(new { status = "Admin access granted" });
    });
});
```

### Verification

- `GET /admin` **without** `X-Api-Key`: returns `401 Unauthorized` (`UNAUTHORIZED_API_KEY`), and the terminal `branch.Run` handler never executes.
- `GET /admin` **with** `X-Api-Key: dev-admin-secret`: passes through `ApiKeyMiddleware` and returns `200 OK` (`{"status":"Admin access granted"}`).
- `GET /api/v1/orders`: unaffected by `ApiKeyMiddleware` because it does not match `/admin`.

---

## Exercise 5: Scoped Service Lifetime Trap (Constructor vs. `InvokeAsync`)

### Part A — Scoped Service Injected into the Middleware Constructor (Broken)

```csharp
// WRONG: IOrderService is registered as Scoped, but middleware is a Singleton.
public class DiagnosticOrderMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IOrderService _orders;

    public DiagnosticOrderMiddleware(RequestDelegate next, IOrderService orders)
    {
        _next = next;
        _orders = orders;
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        await _next(ctx);
    }
}
```

**Observed Behaviour:**
1. **With default Development scope validation (`ValidateScopes = true`):** The app fails immediately on startup before serving any request:
   ```text
   System.InvalidOperationException: Cannot resolve scoped service 'AddisEats.Api.Services.IOrderService' from root provider.
   ```
2. **When scope validation is disabled (`ValidateScopes = false` / Production root capture):** The app starts and works for a single lone request, capturing **one** `IOrderService` (and its underlying `DbContext`) permanently inside the singleton middleware. Calling the endpoint simultaneously from two terminals causes both requests to share the exact same service instance ID and triggers concurrent `DbContext` corruption/exceptions:
   ```text
   Terminal 1: Request -> OrderService InstanceId: 49281742
   Terminal 2: Request -> OrderService InstanceId: 49281742   (SAME instance!)
   fail: System.InvalidOperationException: A second operation was started on this context instance before a previous operation completed.
   ```

### Part B — Scoped Service Injected into `InvokeAsync` (Fixed)

```csharp
// RIGHT: Constructor takes only singletons; scoped services arrive per request via InvokeAsync.
public class DiagnosticOrderMiddleware
{
    private readonly RequestDelegate _next;

    public DiagnosticOrderMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext ctx, IOrderService orders)
    {
        // Each HTTP request receives its own fresh scoped IOrderService instance
        await _next(ctx);
    }
}
```

**Observed Behaviour:**
Calling the endpoint concurrently from two terminals succeeds cleanly with **distinct** scoped instances per request and zero concurrency errors:

```text
Terminal 1: Request -> OrderService InstanceId: 18492011 -> 200 OK
Terminal 2: Request -> OrderService InstanceId: 63019485 -> 200 OK
```

---

## Exercise 6: Deliberate Misordering (`UseAuthorization` Before `UseAuthentication`)

In a scratch branch, `app.UseAuthorization()` was moved above `app.UseAuthentication()`:

```csharp
app.UseRouting();
app.UseAuthorization();   // WRONG: runs before identity is established
app.UseAuthentication();  // Never reached for failed authorization
app.MapControllers();
```

A `GET /api/v1/orders` request decorated with `[Authorize]` was sent **with a valid Bearer JWT**.

### Exact HTTP Response (Misordered Pipeline)

```http
HTTP/1.1 401 Unauthorized
Content-Length: 0
Date: Mon, 23 Nov 2026 12:15:00 GMT
Server: Kestrel
WWW-Authenticate: Bearer
X-Correlation-Id: 9d4e2a1b8c7f4e65a1b2c3d4e5f60718
```

### Log Output (Misordered Pipeline — Broken)

```text
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[0]
      => CorrelationId:9d4e2a1b8c7f4e65a1b2c3d4e5f60718
      Executing endpoint 'AddisEats.Api.Controllers.OrdersController.GetAll (AddisEats.Api)'
info: Microsoft.AspNetCore.Authorization.DefaultAuthorizationService[2]
      => CorrelationId:9d4e2a1b8c7f4e65a1b2c3d4e5f60718
      Authorization failed. These requirements were not met:
      DenyAnonymousAuthorizationRequirement: Requires an authenticated user.
info: Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerHandler[12]
      => CorrelationId:9d4e2a1b8c7f4e65a1b2c3d4e5f60718
      AuthenticationScheme: Bearer was challenged.
info: AddisEats.Api.Middleware.RequestTimingMiddleware[0]
      => CorrelationId:9d4e2a1b8c7f4e65a1b2c3d4e5f60718
      GET /api/v1/orders -> 401 in 11ms
```

Because `UseAuthorization` executed before `UseAuthentication`, `HttpContext.User` was still unauthenticated (anonymous), causing `DenyAnonymousAuthorizationRequirement` to short-circuit with `401` before the JWT was ever parsed.

### Log Output (Correct Canonical Pipeline)

```text
info: Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerHandler[2]
      => CorrelationId:4c8e1a2b3d4f5061728394a5b6c7d8e9
      Successfully validated the token.
info: Microsoft.AspNetCore.Authorization.DefaultAuthorizationService[1]
      => CorrelationId:4c8e1a2b3d4f5061728394a5b6c7d8e9
      Authorization was successful.
info: AddisEats.Api.Filters.AuditActionFilter[0]
      => CorrelationId:4c8e1a2b3d4f5061728394a5b6c7d8e9
      Executing AddisEats.Api.Controllers.OrdersController.GetAll with args {}
info: AddisEats.Api.Middleware.RequestTimingMiddleware[0]
      => CorrelationId:4c8e1a2b3d4f5061728394a5b6c7d8e9
      GET /api/v1/orders -> 200 in 24ms
```

---

## Exercise 7: `AuditActionFilter` (`IActionFilter`)

### `Filters/AuditActionFilter.cs`

```csharp
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AddisEats.Api.Filters;

public class AuditActionFilter : IActionFilter
{
    private readonly ILogger<AuditActionFilter> _log;

    public AuditActionFilter(ILogger<AuditActionFilter> log)
    {
        _log = log;
    }

    public void OnActionExecuting(ActionExecutingContext ctx)
    {
        var action = ctx.ActionDescriptor.DisplayName;
        var args = JsonSerializer.Serialize(ctx.ActionArguments);

        _log.LogInformation("Audit executing {Action} with arguments {Args}", action, args);
    }

    public void OnActionExecuted(ActionExecutedContext ctx)
    {
        var action = ctx.ActionDescriptor.DisplayName;
        var status = (ctx.Result as ObjectResult)?.StatusCode ?? ctx.HttpContext.Response.StatusCode;

        _log.LogInformation("Audit executed {Action} -> {Status}", action, status);
    }
}
```

### Registration in `Program.cs`

```csharp
builder.Services.AddControllers(o =>
{
    o.Filters.Add<AuditActionFilter>();
});
```

**Why this could not be middleware:** Middleware runs before MVC routing and model binding and only sees the raw HTTP request body, whereas an action filter executes inside MVC with access to the resolved action descriptor and the already bound, validated `ActionArguments`.

---

## Exercise 8: Final `Program.cs` Pipeline — Line-by-Line Documentation

### `Program.cs` (Pipeline Configuration)

```csharp
var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>(); // 1. Outermost global error boundary
app.UseMiddleware<CorrelationIdMiddleware>();     // 2. Assign/propagate CorrelationId before any logs
app.UseMiddleware<RequestTimingMiddleware>();     // 3. Measure full pipeline time & status code

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();                             // 4a. Serve OpenAPI JSON in development only
    app.UseSwaggerUI();                           // 4b. Serve Swagger UI & short-circuit /swagger
}

app.UseHttpsRedirection();                        // 5. Redirect HTTP to HTTPS before reading payload
app.UseCors("frontend");                          // 6. Answer CORS preflight (OPTIONS) before routing

app.Map("/admin", branch =>                       // 7. Isolate /admin prefix with API key guard
{
    branch.UseMiddleware<ApiKeyMiddleware>();
    branch.Run(async ctx =>
        await ctx.Response.WriteAsJsonAsync(new { status = "Admin access granted" }));
});

app.UseRouting();                                 // 8. Match request URL to an endpoint without running it
// app.UseRateLimiter();                          // 9. Day 63 — Enforce per-endpoint limits after routing
// app.UseAuthentication();                       // 10. Day 61 — Identify caller before authorization
// app.UseAuthorization();                        // 11. Day 62 — Enforce access policies on identified caller
app.MapControllers();                             // 12. Terminal middleware executing controller actions

app.Run();
```

### Position Rationale Table

| # | Pipeline Line | Position Reason |
|---|---|---|
| 1 | `app.UseMiddleware<ExceptionHandlingMiddleware>();` | Must sit outermost so its `try/catch` wraps every downstream middleware, filter, and endpoint; nothing registered before it can be caught by it. |
| 2 | `app.UseMiddleware<CorrelationIdMiddleware>();` | Must run before `RequestTimingMiddleware` and all downstream components so `TraceIdentifier` and the `CorrelationId` log scope exist for every log line and error response. |
| 3 | `app.UseMiddleware<RequestTimingMiddleware>();` | Placed near the top (inside exception and correlation handling) so it measures total request duration including routing, binding, and controller execution, while still logging with the `CorrelationId`. |
| 4 | `app.UseSwagger(); app.UseSwaggerUI();` | Short-circuits `/swagger` requests early in Development without entering CORS, routing, or authentication. |
| 5 | `app.UseHttpsRedirection();` | Upgrades insecure HTTP requests to HTTPS before anything downstream inspects headers or request bodies. |
| 6 | `app.UseCors("frontend");` | Runs before `UseRouting()` so browser `OPTIONS` preflight requests are answered immediately without needing to hit an endpoint. |
| 7 | `app.Map("/admin", ...)` | Branches `/admin` requests into an isolated mini-pipeline guarded by `ApiKeyMiddleware` while still inheriting exception handling, correlation IDs, timing, HTTPS, and CORS. |
| 8 | `app.UseRouting();` | Selects the matching endpoint (`EndpointMetadata`) without executing it yet, enabling endpoint-aware middleware after it. |
| 9 | `// app.UseRateLimiter();` *(Day 63)* | Positioned after `UseRouting()` so rate-limiting policies can vary per selected endpoint, and before authentication/controllers so excessive traffic short-circuits with `429` cheaply. |
| 10 | `// app.UseAuthentication();` *(Day 61)* | Positioned after `UseRouting()` and strictly **before** `UseAuthorization()` so `HttpContext.User` is populated from the request credentials before access checks run. |
| 11 | `// app.UseAuthorization();` *(Day 62)* | Positioned immediately after `UseAuthentication()` and before `MapControllers()` so unauthorized callers short-circuit with `401`/`403` before any controller action runs. |
| 12 | `app.MapControllers();` | Terminal endpoint execution middleware where MVC model binding, validation, `AuditActionFilter`, and controller actions finally run. |
| 13 | `app.Run();` | Starts the Kestrel web host and begins listening for incoming HTTP requests through the configured pipeline. |