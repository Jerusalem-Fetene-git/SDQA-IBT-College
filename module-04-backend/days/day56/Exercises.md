# Module 4 · Day 56 — Routing & Controllers (Exercises)

> **Track:** .NET (C#) · Module 4 — Backend Track  
> **Capstone Repository:** `AddisEats.Api` (`net8.0`)  
> **Git Workflow Note:** Push one commit per exercise.

---

## Table of Contents
1. [Exercise 1 — `:int` Route Constraints (`404` vs. `400`)](#exercise-1--int-route-constraints-404-vs-400)
2. [Exercise 2 — Mismatched Route & Method Parameter Names](#exercise-2--mismatched-route--method-parameter-names)
3. [Exercise 3 — `RestaurantQuery` Bound with `[FromQuery]`](#exercise-3--restaurantquery-bound-with-fromquery)
4. [Exercise 4 — Multi-Value `Areas` Query Filter](#exercise-4--multi-value-areas-query-filter)
5. [Exercise 5 — Deliberate Ambiguous Routes & Two Fixes](#exercise-5--deliberate-ambiguous-routes--two-fixes)
6. [Exercise 6 — `ActionResult<RestaurantDto>` & Swagger Schema](#exercise-6--actionresultrestaurantdto--swagger-schema)
7. [Exercise 7 — `OrdersController` & `CreatedAtAction` (`201` + `Location`)](#exercise-7--orderscontroller--createdataction-201--location)
8. [Exercise 8 — JSON Options (`camelCase`, Omit Nulls, String Enums)](#exercise-8--json-options-camelcase-omit-nulls-string-enums)

---

## Exercise 1 — `:int` Route Constraints (`404` vs. `400`)

Update the route templates in `Controllers/RestaurantsController.cs` to add `:int` constraints on every `id` segment:

```csharp
[HttpGet("{id:int}")]
public IActionResult GetOne(int id)
{
    var found = _service.GetById(id);
    if (found is null)
    {
        return NotFound();
    }

    return Ok(found.ToDto());
}

[HttpGet("{id:int}/menu")]
public IActionResult GetMenu(int id, [FromQuery] string? category)
{
    if (_service.GetById(id) is null)
    {
        return NotFound();
    }

    var items = _menu.ForRestaurant(id, category)
        .Select(m => m.ToDto())
        .ToList();

    return Ok(items);
}
```

### Verification
- **Before (`{id}`):** `GET /api/v1/restaurants/abc` matched the route and failed `int` model binding, returning **`400 Bad Request`**.
- **After (`{id:int}`):** `GET /api/v1/restaurants/abc` fails the `:int` route constraint before any action runs, so routing matches nothing and returns **`404 Not Found`** (the same applies to `GET /api/v1/restaurants/abc/menu`).

---

## Exercise 2 — Mismatched Route & Method Parameter Names

Temporarily rename the route placeholder in `RestaurantsController.cs` so it no longer matches the C# parameter name `id`:

```csharp
[HttpGet("{restaurantId:int}")]
public IActionResult GetOne(int id)
{
    var found = _service.GetById(id);
    if (found is null)
    {
        return NotFound();
    }

    return Ok(found.ToDto());
}
```

### Recorded Observation
Calling `GET /api/v1/restaurants/1` returns **`404 Not Found`** even though restaurant `1` exists, because model binding looks for a route or query value named `id`, finds nothing, leaves `id` at its default value (`0`), and `_service.GetById(0)` returns `null`. (In Swagger, `restaurantId` appears as a required path parameter while `id` appears separately as an optional query parameter.)

### One-Line Explanation
Route templates inside `[HttpGet("...")]` are plain string literals evaluated at runtime by ASP.NET Core routing and model binding, not checked against C# method parameter names by the compiler.

*(Restore `[HttpGet("{id:int}")]` before moving to Exercise 3.)*

---

## Exercise 3 — `RestaurantQuery` Bound with `[FromQuery]`

**`Models/RestaurantQuery.cs`**
```csharp
namespace AddisEats.Api.Models;

public class RestaurantQuery
{
    public string? Area { get; set; }
    public decimal? MaxFeeEtb { get; set; }
    public int Page { get; set; } = 1;
    public int Limit { get; set; } = 20;
}
```

**`Services/IRestaurantService.cs`**
```csharp
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public interface IRestaurantService
{
    IReadOnlyList<Restaurant> Search(RestaurantQuery query);
    Restaurant? GetById(int id);
    int CountAll(string? area);
}
```

**`Services/RestaurantService.cs`**
```csharp
public IReadOnlyList<Restaurant> Search(RestaurantQuery query)
{
    int safePage = query.Page < 1 ? 1 : query.Page;
    int safeLimit = query.Limit < 1 ? 20 : query.Limit;

    return _all
        .Where(r => r.IsActive)
        .Where(r => string.IsNullOrWhiteSpace(query.Area) || r.Area == query.Area)
        .Where(r => query.MaxFeeEtb is null || r.DeliveryFeeEtb <= query.MaxFeeEtb.Value)
        .OrderBy(r => r.Name)
        .Skip((safePage - 1) * safeLimit)
        .Take(safeLimit)
        .ToList();
}
```

**`Controllers/RestaurantsController.cs`**
```csharp
[HttpGet]
public IActionResult GetAll([FromQuery] RestaurantQuery query)
{
    var results = _service.Search(query)
        .Select(r => r.ToDto())
        .ToList();

    return Ok(new { data = results, page = query.Page, pageSize = query.Limit });
}
```

### Sample Request
`GET /api/v1/restaurants?area=Bole&maxFeeEtb=50&page=1&limit=5` returns only active Bole restaurants whose `DeliveryFeeEtb <= 50m`.

---

## Exercise 4 — Multi-Value `Areas` Query Filter

Add `Areas` to `Models/RestaurantQuery.cs`:

```csharp
namespace AddisEats.Api.Models;

public class RestaurantQuery
{
    public string? Area { get; set; }
    public List<string> Areas { get; set; } = new();
    public decimal? MaxFeeEtb { get; set; }
    public int Page { get; set; } = 1;
    public int Limit { get; set; } = 20;
}
```

Update `Search` in `Services/RestaurantService.cs`:

```csharp
public IReadOnlyList<Restaurant> Search(RestaurantQuery query)
{
    int safePage = query.Page < 1 ? 1 : query.Page;
    int safeLimit = query.Limit < 1 ? 20 : query.Limit;

    return _all
        .Where(r => r.IsActive)
        .Where(r => string.IsNullOrWhiteSpace(query.Area) || r.Area == query.Area)
        .Where(r => query.Areas.Count == 0 || query.Areas.Contains(r.Area))
        .Where(r => query.MaxFeeEtb is null || r.DeliveryFeeEtb <= query.MaxFeeEtb.Value)
        .OrderBy(r => r.Name)
        .Skip((safePage - 1) * safeLimit)
        .Take(safeLimit)
        .ToList();
}
```

### Verification
- **`GET /api/v1/restaurants?areas=Bole&areas=Piassa`** → binds `Areas = ["Bole", "Piassa"]` and returns all 8 restaurants across Bole (5) and Piassa (3).
- **`GET /api/v1/restaurants`** *(no `areas` parameter)* → `query.Areas.Count == 0` evaluates to `true`, returning all 12 active restaurants instead of an empty list.

---

## Exercise 5 — Deliberate Ambiguous Routes & Two Fixes

### Deliberately Broken Code (`Controllers/RestaurantsController.cs`)
```csharp
[HttpGet("{id}")]
public IActionResult GetOne(int id) => Ok(_service.GetById(id)?.ToDto());

[HttpGet("{name}")]
public IActionResult GetByName(string name) => Ok(name);
```

### Recorded Exceptions
1. **When requesting `GET /api/v1/restaurants/1`:**
```text
Microsoft.AspNetCore.Routing.Matching.AmbiguousMatchException: The request matched multiple endpoints. Matches:
AddisEats.Api.Controllers.RestaurantsController.GetOne (AddisEats.Api)
AddisEats.Api.Controllers.RestaurantsController.GetByName (AddisEats.Api)
   at Microsoft.AspNetCore.Routing.Matching.DefaultEndpointSelector.ReportAmbiguity(Span`1 candidateState)
```

2. **When loading Swagger (`/swagger/v1/swagger.json`):**
```text
Swashbuckle.AspNetCore.SwaggerGen.SwaggerGeneratorException: Conflicting method/path combination "GET api/v1/Restaurants/{id}" for actions - AddisEats.Api.Controllers.RestaurantsController.GetOne (AddisEats.Api),AddisEats.Api.Controllers.RestaurantsController.GetByName (AddisEats.Api). Actions require a unique method/path combination for Swagger/OpenAPI 3.0. Use ConflictingActionsResolver as a workaround
```

### Fix 1 — Using a Route Constraint
```csharp
[HttpGet("{id:int}")]
public IActionResult GetOne(int id)
{
    var found = _service.GetById(id);
    return found is null ? NotFound() : Ok(found.ToDto());
}

[HttpGet("{name:alpha}")]
public IActionResult GetByName(string name)
{
    return Ok(new { name });
}
```
*(Routing now separates `/restaurants/1` from `/restaurants/Yod` at runtime via `:int` vs. `:alpha`. Note that OpenAPI/Swagger still treats `{id}` and `{name}` at the same path level as a single path template unless given distinct literal paths as shown in Fix 2.)*

### Fix 2 — Using a Distinct Literal Path *(Recommended)*
```csharp
[HttpGet("{id:int}")]
public IActionResult GetOne(int id)
{
    var found = _service.GetById(id);
    return found is null ? NotFound() : Ok(found.ToDto());
}

[HttpGet("by-name/{name}")]
public IActionResult GetByName(string name)
{
    return Ok(new { name });
}
```
*(Both ASP.NET Core routing and Swagger/OpenAPI now resolve `/api/v1/restaurants/{id}` and `/api/v1/restaurants/by-name/{name}` cleanly.)*

---

## Exercise 6 — `ActionResult<RestaurantDto>` & Swagger Schema

Update `GetOne` in `Controllers/RestaurantsController.cs`:

```csharp
[HttpGet("{id:int}")]
public ActionResult<RestaurantDto> GetOne(int id)
{
    var found = _service.GetById(id);
    if (found is null)
    {
        return NotFound();
    }

    return found.ToDto();
}
```

### Before vs. After in Swagger UI
- **Before (`IActionResult`):** The `200 OK` response section in Swagger shows **no example value or schema** because `IActionResult` hides the concrete DTO type from OpenAPI generation.
- **After (`ActionResult<RestaurantDto>`):** Swagger automatically inspects the generic type argument and displays the full **`RestaurantDto`** schema under `200 OK`:
  ```json
  {
    "id": 0,
    "name": "string",
    "area": "string",
    "deliveryFeeEtb": 0
  }
  ```

### Screenshots
*(Capture locally from `http://localhost:5217/swagger` and commit under `docs/`:)*
```markdown
![Swagger Before ActionResult<RestaurantDto>](docs/swagger-before.png)
![Swagger After ActionResult<RestaurantDto>](docs/swagger-after.png)
```

---

## Exercise 7 — `OrdersController` & `CreatedAtAction` (`201` + `Location`)

**`Models/OrderStatus.cs`**
```csharp
namespace AddisEats.Api.Models;

public enum OrderStatus
{
    Placed,
    Preparing,
    OutForDelivery,
    Delivered
}
```

**`Models/Order.cs`**
```csharp
namespace AddisEats.Api.Models;

public class Order
{
    public int Id { get; init; }
    public int RestaurantId { get; init; }
    public string CustomerName { get; set; } = "";
    public string Area { get; set; } = "";
    public decimal TotalEtb { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Placed;
    public string? DeliveryNote { get; set; }
}
```

**`Models/Dtos/OrderDtos.cs`**
```csharp
using AddisEats.Api.Models;

namespace AddisEats.Api.Models.Dtos;

public record CreateOrderRequest(
    int RestaurantId,
    string CustomerName,
    string Area,
    decimal TotalEtb,
    string? DeliveryNote);

public record OrderDto(
    int Id,
    int RestaurantId,
    string CustomerName,
    string Area,
    decimal TotalEtb,
    OrderStatus Status,
    string? DeliveryNote);

public static class OrderMapping
{
    public static OrderDto ToDto(this Order o)
        => new OrderDto(
            o.Id,
            o.RestaurantId,
            o.CustomerName,
            o.Area,
            o.TotalEtb,
            o.Status,
            o.DeliveryNote);
}
```

**`Services/IOrderService.cs` & `Services/OrderService.cs`**
```csharp
using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Services;

public interface IOrderService
{
    Order? GetById(int id);
    Order Create(CreateOrderRequest request);
}

public class OrderService : IOrderService
{
    // Note: in-memory list for Day 56 exercises; Day 76 replaces with PostgreSQL
    private static readonly List<Order> _orders = new();
    private static int _nextId = 1;

    public Order? GetById(int id) => _orders.FirstOrDefault(o => o.Id == id);

    public Order Create(CreateOrderRequest request)
    {
        var order = new Order
        {
            Id = _nextId++,
            RestaurantId = request.RestaurantId,
            CustomerName = request.CustomerName,
            Area = request.Area,
            TotalEtb = request.TotalEtb,
            Status = OrderStatus.Placed,
            DeliveryNote = request.DeliveryNote
        };

        _orders.Add(order);
        return order;
    }
}
```

Register in `Program.cs`:
```csharp
builder.Services.AddScoped<IOrderService, OrderService>();
```

**`Controllers/OrdersController.cs`**
```csharp
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orders;

    public OrdersController(IOrderService orders) => _orders = orders;

    [HttpGet("{id:int}")]
    public ActionResult<OrderDto> GetOne(int id)
    {
        var order = _orders.GetById(id);
        if (order is null)
        {
            return NotFound();
        }

        return order.ToDto();
    }

    [HttpPost]
    public ActionResult<OrderDto> Create([FromBody] CreateOrderRequest request)
    {
        var created = _orders.Create(request);
        var dto = created.ToDto();

        return CreatedAtAction(
            nameof(GetOne),
            new { id = dto.Id },
            dto);
    }
}
```

### Confirming the `201 Created` & `Location` Header
Request (`POST /api/v1/orders`):
```json
{
  "restaurantId": 1,
  "customerName": "Almaz Bekele",
  "area": "Bole",
  "totalEtb": 470.00,
  "deliveryNote": null
}
```

Response headers:
```http
HTTP/1.1 201 Created
Content-Type: application/json; charset=utf-8
Location: http://localhost:5217/api/v1/Orders/1
```

---

## Exercise 8 — JSON Options (`camelCase`, Omit Nulls, String Enums)

Configure `AddJsonOptions` in `Program.cs`:

```csharp
using System.Text.Json;
using System.Text.Json.Serialization;

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
```

### Response Body Before vs. After (`GET /api/v1/orders/1`)

**Before** *(enum serialised as integer `0`; `null` property `"deliveryNote": null` included)*:
```json
{
  "id": 1,
  "restaurantId": 1,
  "customerName": "Almaz Bekele",
  "area": "Bole",
  "totalEtb": 470.00,
  "status": 0,
  "deliveryNote": null
}
```

**After** *(`camelCase` property names; `null` fields omitted; enum serialised as `"Placed"`)*:
```json
{
  "id": 1,
  "restaurantId": 1,
  "customerName": "Almaz Bekele",
  "area": "Bole",
  "totalEtb": 470.00,
  "status": "Placed"
}
```