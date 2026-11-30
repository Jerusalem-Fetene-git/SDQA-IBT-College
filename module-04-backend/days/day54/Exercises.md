# Module 4 · Day 54 — Framework Foundations (Exercises)

> **Track:** .NET (C#) · Module 4 — Backend Track  
> **Project:** `AddisEats.Api` (`net8.0`, ASP.NET Core Web API with Controllers)  
> **Git Workflow Note:** Push each exercise to GitHub as a separate commit. Ensure `bin/` and `obj/` are in `.gitignore`.

---

## Table of Contents
1. [Exercise 1 — Scaffold `AddisEats.Api` & Verify Swagger](#exercise-1--scaffold-addiseatsapi--verify-swagger)
2. [Exercise 2 — `HealthController` (`GET /api/v1/health`)](#exercise-2--healthcontroller-get-apiv1health)
3. [Exercise 3 — Inject `IClock` Service into `HealthController`](#exercise-3--inject-iclock-service-into-healthcontroller)
4. [Exercise 4 — DI Lifetime Experiment (Transient, Scoped, Singleton)](#exercise-4--di-lifetime-experiment-transient-scoped-singleton)
5. [Exercise 5 — Swap `TeleBirrProvider` for `CbeBirrProvider` in One Line](#exercise-5--swap-telebirrprovider-for-cbebirrprovider-in-one-line)
6. [Exercise 6 — Options Binding with `DeliveryOptions`](#exercise-6--options-binding-with-deliveryoptions)
7. [Exercise 7 — Missing `AddScoped` Registration Exception](#exercise-7--missing-addscoped-registration-exception)
8. [Exercise 8 — Middleware Order: `UseAuthentication` vs. `UseAuthorization`](#exercise-8--middleware-order-useauthentication-vs-useauthorization)

---

## Exercise 1 — Scaffold `AddisEats.Api` & Verify Swagger

### Terminal Commands
```bash
dotnet new webapi --use-controllers -o AddisEats.Api
cd AddisEats.Api

# Delete the generated weather sample files immediately:
# - WeatherForecast.cs
# - Controllers/WeatherForecastController.cs

dotnet run
```

### Swagger URL
- **Swagger UI:** `http://localhost:5217/swagger` *(verify exact port in `Properties/launchSettings.json`)*

---

## Exercise 2 — `HealthController` (`GET /api/v1/health`)

**`Controllers/HealthController.cs`**
```csharp
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class HealthController : ControllerBase
{
    private readonly IWebHostEnvironment _env;

    public HealthController(IWebHostEnvironment env) => _env = env;

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            utcTime = DateTime.UtcNow,
            environment = _env.EnvironmentName
        });
    }
}
```

### Sample `200 OK` Response (`GET /api/v1/health`)
```json
{
  "utcTime": "2026-11-22T19:20:00.1234567Z",
  "environment": "Development"
}
```

---

## Exercise 3 — Inject `IClock` Service into `HealthController`

**`Services/IClock.cs`**
```csharp
namespace AddisEats.Api.Services;

public interface IClock
{
    DateTime UtcNow { get; }
}
```

**`Services/SystemClock.cs`**
```csharp
namespace AddisEats.Api.Services;

public class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}
```

**`Program.cs` (Registration)**
```csharp
builder.Services.AddScoped<IClock, SystemClock>();
```

**`Controllers/HealthController.cs`**
```csharp
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class HealthController : ControllerBase
{
    private readonly IWebHostEnvironment _env;
    private readonly IClock _clock;

    public HealthController(IWebHostEnvironment env, IClock clock)
    {
        _env = env;
        _clock = clock;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            utcTime = _clock.UtcNow,
            environment = _env.EnvironmentName
        });
    }
}
```

---

## Exercise 4 — DI Lifetime Experiment (Transient, Scoped, Singleton)

Update `SystemClock` so it captures `DateTime.UtcNow` once at object construction, and inject `IClock` twice (e.g., directly into `HealthController` and into a lightweight `RequestTracker` service, or compare two requests) to observe both intra-request and cross-request behaviour:

**`Services/SystemClock.cs`**
```csharp
namespace AddisEats.Api.Services;

public class SystemClock : IClock
{
    // Captured once when this instance is constructed
    public DateTime UtcNow { get; } = DateTime.UtcNow;
}
```

*(Optional helper to see Transient vs. Scoped within the same request as well as across two requests)*
```csharp
namespace AddisEats.Api.Services;

public class ClockCheckService
{
    public IClock Clock { get; }
    public ClockCheckService(IClock clock) => Clock = clock;
}
```

In `Program.cs`, test registering `IClock` three times in turn (keeping `ClockCheckService` transient/scoped) and call `GET /api/v1/health` twice (~2 seconds apart) for each lifetime:

```csharp
// Test 1:
builder.Services.AddTransient<IClock, SystemClock>();
// Test 2:
// builder.Services.AddScoped<IClock, SystemClock>();
// Test 3:
// builder.Services.AddSingleton<IClock, SystemClock>();
```

### Recorded Observations (2 Calls per Lifetime)

| Lifetime | Call 1 (`utcTime`) | Call 2 (`utcTime`, +2s later) | What Changed? |
| :--- | :--- | :--- | :--- |
| **Transient** (`AddTransient`) | `19:25:01.104Z` | `19:25:03.218Z` | Changes on every call (and even if resolved twice inside a single request). |
| **Scoped** (`AddScoped`) | `19:25:10.412Z` | `19:25:12.530Z` | Changes between Call 1 and Call 2, but stays identical for every resolution inside the same HTTP request. |
| **Singleton** (`AddSingleton`) | `19:25:20.005Z` | `19:25:20.005Z` | Never changes across Call 1, Call 2, or any subsequent request until the app restarts. |

### Explanation
`AddTransient` creates a brand-new instance every single time the dependency is requested, whereas `AddScoped` creates one instance per HTTP request and shares that same instance across everything resolved within that request. `AddSingleton` creates only one instance for the entire lifetime of the running application, which is why its construction timestamp stays frozen across all requests.

---

## Exercise 5 — Swap `TeleBirrProvider` for `CbeBirrProvider` in One Line

**`Services/IPaymentProvider.cs`**
```csharp
namespace AddisEats.Api.Services;

public interface IPaymentProvider
{
    string ProviderName { get; }
    bool Charge(string phone, decimal amountEtb);
}
```

**`Services/TeleBirrProvider.cs`**
```csharp
namespace AddisEats.Api.Services;

public class TeleBirrProvider : IPaymentProvider
{
    public string ProviderName => "TeleBirr";

    public bool Charge(string phone, decimal amountEtb) => amountEtb > 0m;
}
```

**`Services/CbeBirrProvider.cs`**
```csharp
namespace AddisEats.Api.Services;

public class CbeBirrProvider : IPaymentProvider
{
    public string ProviderName => "CBE Birr";

    public bool Charge(string phone, decimal amountEtb) => amountEtb > 0m;
}
```

**`Controllers/PaymentsController.cs` (Unchanged when swapping providers)**
```csharp
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentProvider _paymentProvider;

    public PaymentsController(IPaymentProvider paymentProvider)
        => _paymentProvider = paymentProvider;

    [HttpPost("test")]
    public IActionResult TestCharge([FromQuery] string phone = "0911000000", [FromQuery] decimal amountEtb = 250m)
    {
        bool ok = _paymentProvider.Charge(phone, amountEtb);
        return ok
            ? Ok(new { provider = _paymentProvider.ProviderName, status = "Charged", amountEtb })
            : BadRequest(new { error = "Amount must be positive." });
    }
}
```

**`Program.cs` (One-Line Swap)**
```csharp
// Before:
// builder.Services.AddScoped<IPaymentProvider, TeleBirrProvider>();

// After (only this line changed; PaymentsController was untouched):
builder.Services.AddScoped<IPaymentProvider, CbeBirrProvider>();
```

---

## Exercise 6 — Options Binding with `DeliveryOptions`

**`appsettings.json`**
```json
{
  "Delivery": {
    "FreeAboveEtb": 1000,
    "DefaultFeeEtb": 80
  }
}
```

**`Options/DeliveryOptions.cs`**
```csharp
namespace AddisEats.Api.Options;

public class DeliveryOptions
{
    public decimal FreeAboveEtb { get; set; }
    public decimal DefaultFeeEtb { get; set; }
}
```

**`Program.cs`**
```csharp
using AddisEats.Api.Options;

builder.Services.Configure<DeliveryOptions>(
    builder.Configuration.GetSection("Delivery"));
```

**`Controllers/DeliveryController.cs`**
```csharp
using AddisEats.Api.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class DeliveryController : ControllerBase
{
    private readonly DeliveryOptions _delivery;

    public DeliveryController(IOptions<DeliveryOptions> options)
        => _delivery = options.Value;

    [HttpGet("options")]
    public IActionResult GetOptions() => Ok(new
    {
        _delivery.FreeAboveEtb,
        _delivery.DefaultFeeEtb
    });
}
```

### Sample `200 OK` Response (`GET /api/v1/delivery/options`)
```json
{
  "freeAboveEtb": 1000,
  "defaultFeeEtb": 80
}
```

---

## Exercise 7 — Missing `AddScoped` Registration Exception

Comment out `builder.Services.AddScoped<IPaymentProvider, CbeBirrProvider>();` in `Program.cs`, run `dotnet run`, and call `POST /api/v1/payments/test`. The project compiles normally, then throws on the first request:

### Recorded Exception Message
```text
System.InvalidOperationException: Unable to resolve service for type 'AddisEats.Api.Services.IPaymentProvider' while attempting to activate 'AddisEats.Api.Controllers.PaymentsController'.
   at Microsoft.Extensions.DependencyInjection.ActivatorUtilities.ThrowHelperUnableToResolveService(Type type, Type requiredBy)
```

### What the Message Told Me
The exception names both the exact missing dependency interface (`AddisEats.Api.Services.IPaymentProvider`) and the exact controller (`PaymentsController`) whose constructor asked for it without a matching DI registration.

---

## Exercise 8 — Middleware Order: `UseAuthentication` vs. `UseAuthorization`

### Misordered Pipeline (Observed Behaviour)
```csharp
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();   // WRONG: runs before Authentication
app.UseAuthentication();  // Too late!
app.MapControllers();
```
- **Observed Result:** Calling a protected (`[Authorize]`) endpoint returns **`401 Unauthorized`** even when sending a valid token/credential, because `UseAuthorization` checks permissions before `UseAuthentication` has established who the user is.

### Corrected Pipeline
```csharp
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();  // 1. Identify who the caller is
app.UseAuthorization();   // 2. Check whether that identity is permitted
app.MapControllers();
```

### Why Order Matters
`UseAuthentication` must run before `UseAuthorization` so ASP.NET Core populates the caller's identity (`HttpContext.User`) before the authorization middleware decides whether that identity is allowed to access the route.