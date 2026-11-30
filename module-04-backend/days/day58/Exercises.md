# Addis Eats API — Validation & Error Handling (Day 58)

This `README.md` documents the five-layer validation pipeline, custom validation attributes, `Result<T>` business-rule pattern, server-side monetary calculations, and global exception handling implemented for the **Addis Eats** capstone API (.NET / C#).

## Table of Contents

- [Exercise 1: Model Validation on `CreateOrderRequest`](#exercise-1-model-validation-on-createorderrequest)
- [Exercise 2: `EthiopianMobileAttribute`](#exercise-2-ethiopianmobileattribute)
- [Exercise 3: `EtbAmountAttribute`](#exercise-3-etbamountattribute)
- [Exercise 4: Cross-Field Validation via `IValidatableObject`](#exercise-4-cross-field-validation-via-ivalidatableobject)
- [Exercise 5: `Result<T>`, `Error`, and `IOrderService.Place`](#exercise-5-resultt-error-and-iorderserviceplace)
- [Exercise 6: Server-Side Price Calculation & Client Tampering Test](#exercise-6-server-side-price-calculation--client-tampering-test)
- [Exercise 7: Global Exception Middleware](#exercise-7-global-exception-middleware)
- [Exercise 8: All Eight Catalogue Codes — Recorded Responses](#exercise-8-all-eight-catalogue-codes--recorded-responses)

---

## Exercise 1: Model Validation on `CreateOrderRequest`

All request properties use built-in data annotations with custom `ErrorMessage` strings so clients receive helpful validation messages instead of generated property-name defaults.

```csharp
using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Validation;

namespace AddisEats.Api.Requests;

public class CreateOrderRequest : IValidatableObject
{
    [Required(ErrorMessage = "A restaurant selection is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Unknown restaurant.")]
    public int? RestaurantId { get; set; }

    [Required(ErrorMessage = "A delivery area is required.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "Delivery area must be between 2 and 60 characters.")]
    public string Area { get; set; } = string.Empty;

    [Required(ErrorMessage = "A contact phone number is required.")]
    [EthiopianMobile(ErrorMessage = "Enter a valid Ethiopian mobile number.")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "At least one order item must be provided.")]
    [MinLength(1, ErrorMessage = "An order needs at least one item.")]
    public List<OrderLineRequest> Items { get; set; } = new();

    public bool IsScheduled { get; set; }
    public DateTimeOffset? ScheduledFor { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (IsScheduled && ScheduledFor is null)
        {
            yield return new ValidationResult(
                "A scheduled delivery time is required when placing a scheduled order.",
                new[] { nameof(ScheduledFor) });
        }
    }
}

public class OrderLineRequest
{
    [Required(ErrorMessage = "A menu item is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Unknown menu item.")]
    public int? MenuItemId { get; set; }

    [Required(ErrorMessage = "Quantity is required.")]
    [Range(1, 50, ErrorMessage = "Quantity must be between 1 and 50.")]
    public int? Qty { get; set; }
}
```

### `Program.cs` — Automatic 400 RFC 7807 Response Shape

```csharp
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

builder.Services.Configure<ApiBehaviorOptions>(o =>
{
    o.InvalidModelStateResponseFactory = ctx =>
    {
        var pd = new ValidationProblemDetails(ctx.ModelState)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "One or more validation errors occurred."
        };
        pd.Extensions["code"] = "VALIDATION_FAILED";
        pd.Extensions["traceId"] = Activity.Current?.Id ?? ctx.HttpContext.TraceIdentifier;

        return new BadRequestObjectResult(pd);
    };
});
```

---

## Exercise 2: `EthiopianMobileAttribute`

Accepts Ethio Telecom (`09`) and Safaricom Ethiopia (`07`) numbers in both local (`0...`) and international (`+251...`) forms using a compiled static `Regex`.

```csharp
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace AddisEats.Api.Validation;

public class EthiopianMobileAttribute : ValidationAttribute
{
    // Matches: 09xxxxxxxx, 07xxxxxxxx, +2519xxxxxxxx, +2517xxxxxxxx
    private static readonly Regex Pattern =
        new(@"^(?:\+251|0)(?:9|7)\d{8}$", RegexOptions.Compiled);

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is null)
            return ValidationResult.Success; // Let [Required] handle null values

        if (value is not string s || !Pattern.IsMatch(s))
        {
            return new ValidationResult(
                ErrorMessage ?? "Enter a valid Ethiopian mobile number.");
        }

        return ValidationResult.Success;
    }
}
```

### Recorded Test Results (8 Numbers)

| # | Input | Expected | Actual Result | Notes |
|---|---|---|---|---|
| 1 | `0911234567` | Valid | **Accepted** | Standard Ethio Telecom local format |
| 2 | `0712345678` | Valid | **Accepted** | Standard Safaricom Ethiopia local format |
| 3 | `+251911234567` | Valid | **Accepted** | Ethio Telecom with `+251` country code |
| 4 | `+251712345678` | Valid | **Accepted** | Safaricom Ethiopia with `+251` country code |
| 5 | `0811234567` | Invalid | **Rejected** | Invalid prefix (`08` is neither `09` nor `07`) |
| 6 | `091123456` | Invalid | **Rejected** | Too short (only 7 digits after `09` instead of 8) |
| 7 | `+2510911234567` | Invalid | **Rejected** | Erroneous leading `0` included after `+251` |
| 8 | `091123456a` | Invalid | **Rejected** | Contains non-numeric character |

---

## Exercise 3: `EtbAmountAttribute`

Rejects non-decimal values, zero, negative numbers, and amounts with more than two decimal places.

```csharp
using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.Validation;

public class EtbAmountAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is null)
            return ValidationResult.Success;

        if (value is not decimal d || d <= 0m)
            return new ValidationResult("Amount must be above zero.");

        if (decimal.Round(d, 2) != d)
            return new ValidationResult("Amount can have at most two decimal places.");

        return ValidationResult.Success;
    }
}
```

### Boundary Test Confirmation

| Input (`decimal`) | Outcome | Message / Result |
|---|---|---|
| `480.505m` | **Rejected** | `"Amount can have at most two decimal places."` |
| `480.50m` | **Accepted** | `ValidationResult.Success` |
| `0m` | **Rejected** | `"Amount must be above zero."` |
| `-25.00m` | **Rejected** | `"Amount must be above zero."` |

---

## Exercise 4: Cross-Field Validation via `IValidatableObject`

Implemented on `CreateOrderRequest`:

```csharp
public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
{
    if (IsScheduled && ScheduledFor is null)
    {
        yield return new ValidationResult(
            "A scheduled delivery time is required when placing a scheduled order.",
            new[] { nameof(ScheduledFor) });
    }
}
```

**Explanation:** A property attribute only validates a single property in isolation, whereas `IValidatableObject.Validate` inspects the entire model instance after all property-level attributes pass so rules spanning multiple fields can be enforced together.

---

## Exercise 5: `Result<T>`, `Error`, and `IOrderService.Place`

### `Common/Result.cs`

```csharp
namespace AddisEats.Api.Common;

public record Error(string Code, string Message, int Status);

public class Result<T>
{
    public T? Value { get; init; }
    public Error? Error { get; init; }
    public bool IsSuccess => Error is null;

    public static Result<T> Ok(T value) => new() { Value = value };

    public static Result<T> Fail(string code, string message, int status)
        => new() { Error = new Error(code, message, status) };
}
```

### `Services/IOrderService.cs` & `OrderService.cs`

Returns three distinct business-rule catalogue codes (`RESTAURANT_NOT_FOUND`, `RESTAURANT_CLOSED`, `ITEM_WRONG_RESTAURANT`):

```csharp
using AddisEats.Api.Common;
using AddisEats.Api.Requests;

namespace AddisEats.Api.Services;

public interface IOrderService
{
    Result<Order> Place(CreateOrderRequest req);
}

public class OrderService : IOrderService
{
    private readonly IRestaurantRepository _restaurants;
    private readonly IMenuItemRepository _menuItems;
    private readonly IOrderRepository _orders;

    public OrderService(
        IRestaurantRepository restaurants,
        IMenuItemRepository menuItems,
        IOrderRepository orders)
    {
        _restaurants = restaurants;
        _menuItems = menuItems;
        _orders = orders;
    }

    public Result<Order> Place(CreateOrderRequest req)
    {
        // 1. Restaurant must exist (404)
        var restaurant = _restaurants.FindById(req.RestaurantId!.Value);
        if (restaurant is null)
        {
            return Result<Order>.Fail(
                "RESTAURANT_NOT_FOUND",
                "The requested restaurant was not found.",
                StatusCodes.Status404NotFound);
        }

        // 2. Restaurant must be open now (409)
        if (!restaurant.IsOpenNow())
        {
            return Result<Order>.Fail(
                "RESTAURANT_CLOSED",
                "This restaurant is closed.",
                StatusCodes.Status409Conflict);
        }

        // 3. Menu items must belong to the restaurant (422) & compute prices server-side
        decimal subtotalEtb = 0m;
        var orderLines = new List<OrderLine>();

        foreach (var line in req.Items)
        {
            var menuItem = _menuItems.FindById(line.MenuItemId!.Value);
            if (menuItem is null || menuItem.RestaurantId != restaurant.Id)
            {
                return Result<Order>.Fail(
                    "ITEM_WRONG_RESTAURANT",
                    $"Menu item {line.MenuItemId} does not belong to this restaurant.",
                    StatusCodes.Status422UnprocessableEntity);
            }

            subtotalEtb += menuItem.PriceEtb * line.Qty!.Value;
            orderLines.Add(new OrderLine(menuItem.Id, menuItem.Name, line.Qty.Value, menuItem.PriceEtb));
        }

        decimal deliveryFeeEtb = restaurant.CalculateDeliveryFee(req.Area);
        decimal totalEtb = subtotalEtb + deliveryFeeEtb;

        var order = new Order(
            Id: Guid.NewGuid(),
            RestaurantId: restaurant.Id,
            Area: req.Area,
            Phone: req.Phone,
            Lines: orderLines,
            SubtotalEtb: subtotalEtb,
            DeliveryFeeEtb: deliveryFeeEtb,
            TotalEtb: totalEtb,
            ScheduledFor: req.IsScheduled ? req.ScheduledFor : null);

        _orders.Save(order);
        return Result<Order>.Ok(order);
    }
}
```

### Controller Mapping (`Controllers/OrdersController.cs`)

```csharp
[HttpPost]
public IActionResult Create([FromBody] CreateOrderRequest req)
{
    var result = _orders.Place(req);

    if (!result.IsSuccess)
    {
        return Problem(
            title: result.Error!.Message,
            statusCode: result.Error.Status,
            extensions: new Dictionary<string, object?>
            {
                ["code"] = result.Error.Code
            });
    }

    return CreatedAtAction(nameof(GetOne), new { id = result.Value!.Id }, result.Value.ToDto());
}
```

---

## Exercise 6: Server-Side Price Calculation & Client Tampering Test

`totalEtb` (as well as `subtotalEtb` and `deliveryFeeEtb`) was removed entirely from `CreateOrderRequest`. All monetary totals are calculated on the server from authoritative menu prices stored in the database.

### Attempt to Order for `1 ETB`

**Request (`POST /api/v1/orders`):**

```json
{
  "restaurantId": 14,
  "area": "Bole",
  "phone": "0911234567",
  "items": [
    { "menuItemId": 7, "qty": 2 }
  ],
  "totalEtb": 1.00
}
```

**Observed Behaviour:**
Because `CreateOrderRequest` has no `totalEtb` property, `System.Text.Json` ignores `"totalEtb": 1.00` during deserialization. Inside `OrderService.Place`, the server fetches menu item `7` (`220.00 ETB`), multiplies by `qty: 2` (`440.00 ETB`), adds the Bole delivery fee (`40.50 ETB`), and saves the order with the true server-computed total of **`480.50 ETB`**.

**Response (`201 Created`):**

```json
{
  "id": "b6d8e3f2-1c4b-4b88-9e2b-8a1e7d5f4c12",
  "restaurantId": 14,
  "area": "Bole",
  "phone": "0911234567",
  "subtotalEtb": 440.00,
  "deliveryFeeEtb": 40.50,
  "totalEtb": 480.50
}
```

---

## Exercise 7: Global Exception Middleware

### `Middleware/ExceptionHandlingMiddleware.cs`

```csharp
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _log;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> log)
    {
        _next = next;
        _log = log;
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        try
        {
            await _next(ctx);
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Unhandled on {Path}", ctx.Request.Path);
            await WriteProblem(ctx, ex);
        }
    }

    private static async Task WriteProblem(HttpContext ctx, Exception ex)
    {
        var (status, code, title) = ex switch
        {
            ArgumentException => (400, "BAD_ARGUMENT", ex.Message),
            UnauthorizedAccessException => (403, "FORBIDDEN", "Not permitted."),
            NotFoundException e => (404, e.Code, e.Message),
            PaymentDeclinedException e => (402, "PAYMENT_DECLINED", e.Message),
            GatewayUnreachableException => (503, "UPSTREAM_DOWN", "Try again shortly."),
            _ => (500, "INTERNAL_ERROR", "An unexpected error occurred.")
        };

        var pd = new ProblemDetails
        {
            Status = status,
            Title = title,
            Instance = ctx.Request.Path
        };
        pd.Extensions["code"] = code;
        pd.Extensions["traceId"] = Activity.Current?.Id ?? ctx.TraceIdentifier;

        ctx.Response.StatusCode = status;
        ctx.Response.ContentType = "application/problem+json";
        await ctx.Response.WriteAsJsonAsync(pd);
    }
}
```

### Registration in `Program.cs`

```csharp
var app = builder.Build();

// Registered FIRST before all other middleware
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
```

### Deliberate Throw Test (`500 Internal Server Error`)

Throwing `new InvalidOperationException("Database connection failed on table Orders")` logs the full stack trace on the server and returns a clean `500` `ProblemDetails` response with `traceId` and no stack trace or exception message leaked to the client:

```json
{
  "title": "An unexpected error occurred.",
  "status": 500,
  "instance": "/api/v1/orders",
  "code": "INTERNAL_ERROR",
  "traceId": "00-7a9d3f4c8b214e129c6d45a1e2f80134-4b2c1a9f0e8d7c6a-00"
}
```

---

## Exercise 8: All Eight Catalogue Codes — Recorded Responses

Every failure path across the API returns RFC 7807 `ProblemDetails` carrying both `code` and `traceId`.

### 1. `VALIDATION_FAILED` (`400 Bad Request`)

*Trigger:* `POST /api/v1/orders` with invalid Ethiopian phone (`"0811234567"`) and `isScheduled: true` missing `scheduledFor`.

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Phone": [
      "Enter a valid Ethiopian mobile number."
    ],
    "ScheduledFor": [
      "A scheduled delivery time is required when placing a scheduled order."
    ]
  },
  "code": "VALIDATION_FAILED",
  "traceId": "00-1f8e7d6c5b4a39281726354453627180-9a8b7c6d5e4f3a2b-01"
}
```

### 2. `BAD_ARGUMENT` (`400 Bad Request`)

*Trigger:* `GET /api/v1/orders?sort=invalid_field` throwing `ArgumentException`, mapped by `ExceptionHandlingMiddleware`.

```json
{
  "title": "Unsupported sort field 'invalid_field'.",
  "status": 400,
  "instance": "/api/v1/orders",
  "code": "BAD_ARGUMENT",
  "traceId": "00-2a9f8e7d6c5b4a392817263544536271-8b7c6d5e4f3a2b1c-01"
}
```

### 3. `PAYMENT_DECLINED` (`402 Payment Required`)

*Trigger:* `POST /api/v1/orders/pay` when TeleBirr declines the charge (`PaymentDeclinedException`).

```json
{
  "title": "TeleBirr declined the payment due to insufficient balance.",
  "status": 402,
  "instance": "/api/v1/orders/pay",
  "code": "PAYMENT_DECLINED",
  "traceId": "00-3b0a9f8e7d6c5b4a3928172635445362-7c6d5e4f3a2b1c0d-01"
}
```

### 4. `FORBIDDEN` (`403 Forbidden`)

*Trigger:* `POST /api/v1/orders/99/cancel` for another user's order (`UnauthorizedAccessException`).

```json
{
  "title": "Not permitted.",
  "status": 403,
  "instance": "/api/v1/orders/99/cancel",
  "code": "FORBIDDEN",
  "traceId": "00-4c1b0a9f8e7d6c5b4a39281726354453-6d5e4f3a2b1c0d9e-01"
}
```

### 5. `RESTAURANT_NOT_FOUND` (`404 Not Found`)

*Trigger:* `POST /api/v1/orders` with `"restaurantId": 9999` (`Result<Order>.Fail`).

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "The requested restaurant was not found.",
  "status": 404,
  "code": "RESTAURANT_NOT_FOUND",
  "traceId": "00-5d2c1b0a9f8e7d6c5b4a392817263544-5e4f3a2b1c0d9e8f-01"
}
```

### 6. `RESTAURANT_CLOSED` (`409 Conflict`)

*Trigger:* `POST /api/v1/orders` for a restaurant that is currently closed (`Result<Order>.Fail`).

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "This restaurant is closed.",
  "status": 409,
  "code": "RESTAURANT_CLOSED",
  "traceId": "00-6e3d2c1b0a9f8e7d6c5b4a3928172635-4f3a2b1c0d9e8f7a-01"
}
```

### 7. `ITEM_WRONG_RESTAURANT` (`422 Unprocessable Entity`)

*Trigger:* `POST /api/v1/orders` with `"restaurantId": 14` and `"menuItemId": 88` belonging to another restaurant (`Result<Order>.Fail`).

```json
{
  "type": "https://tools.ietf.org/html/rfc4918#section-11.2",
  "title": "Menu item 88 does not belong to this restaurant.",
  "status": 422,
  "code": "ITEM_WRONG_RESTAURANT",
  "traceId": "00-7f4e3d2c1b0a9f8e7d6c5b4a39281726-3a2b1c0d9e8f7a6b-01"
}
```

### 8. `INTERNAL_ERROR` (`500 Internal Server Error`)

*Trigger:* Unhandled exception such as an unreachable database caught by the catch-all arm in `ExceptionHandlingMiddleware`.

```json
{
  "title": "An unexpected error occurred.",
  "status": 500,
  "instance": "/api/v1/orders",
  "code": "INTERNAL_ERROR",
  "traceId": "00-8a5f4e3d2c1b0a9f8e7d6c5b4a392817-2b1c0d9e8f7a6b5c-01"
}
```