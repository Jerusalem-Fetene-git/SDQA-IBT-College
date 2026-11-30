# Module 4 · Day 55 — Building the First API (Exercises)

> **Track:** .NET (C#) · Module 4 — Backend Track  
> **Capstone Repository:** `AddisEats.Api` (`net8.0`)  
> **Git Workflow Note:** Push one commit per exercise. Ensure `bin/` and `obj/` are excluded by `.gitignore`.

---

## Table of Contents
1. [Exercise 1 — Scaffold `AddisEats.Api`, Folder Layout & First Commit](#exercise-1--scaffold-addiseatsapi-folder-layout--first-commit)
2. [Exercise 2 — `Restaurant` Entity, `RestaurantDto` & `ToDto` Extension](#exercise-2--restaurant-entity-restaurantdto--todo-extension)
3. [Exercise 3 — Seed 12 Realistic Restaurants (Unevenly Distributed)](#exercise-3--seed-12-realistic-restaurants-unevenly-distributed)
4. [Exercise 4 — `IRestaurantService` & `RestaurantService` (Scoped DI)](#exercise-4--irestaurantservice--restaurantservice-scoped-di)
5. [Exercise 5 — `GET /api/v1/restaurants` with Filtering & Paging](#exercise-5--get-apiv1restaurants-with-filtering--paging)
6. [Exercise 6 — `GET /api/v1/restaurants/{id}/menu` (404 vs. 200 Empty Array)](#exercise-6--get-apiv1restaurantsidmenu-404-vs-200-empty-array)
7. [Exercise 7 — `AddisEats.Api.http` Test Suite](#exercise-7--addiseatsapihttp-test-suite)
8. [Exercise 8 — CORS Configuration & React Frontend Integration](#exercise-8--cors-configuration--react-frontend-integration)

---

## Exercise 1 — Scaffold `AddisEats.Api`, Folder Layout & First Commit

```bash
dotnet new webapi --use-controllers -o AddisEats.Api
cd AddisEats.Api

# Create the four project folders
mkdir -p Controllers Services Models Models/Dtos Data

# Delete the weather template sample before committing
rm -f Controllers/WeatherForecastController.cs WeatherForecast.cs

# Initialise Git with the official .NET ignore file and push the first commit
git init
dotnet new gitignore
git add .
git commit -m "Scaffold Addis Eats API"
# git remote add origin <your-github-repo-url>
# git push -u origin main
```

---

## Exercise 2 — `Restaurant` Entity, `RestaurantDto` & `ToDto` Extension

**`Models/Restaurant.cs`** *(the domain entity)*
```csharp
namespace AddisEats.Api.Models;

public class Restaurant
{
    public int Id { get; init; }
    public string Name { get; set; } = "";
    public string Area { get; set; } = "";
    public decimal DeliveryFeeEtb { get; set; }
    public bool IsActive { get; set; } = true;
    public string OwnerPhone { get; set; } = "";     // never public
    public decimal CommissionRate { get; set; }      // never public
}
```

**`Models/Dtos/RestaurantDto.cs`** *(what HTTP sees — omits `OwnerPhone` and `CommissionRate`)*
```csharp
namespace AddisEats.Api.Models.Dtos;

public record RestaurantDto(
    int Id,
    string Name,
    string Area,
    decimal DeliveryFeeEtb);
```

**`Models/Dtos/RestaurantMapping.cs`** *(explicit mapping extension method)*
```csharp
using AddisEats.Api.Models;

namespace AddisEats.Api.Models.Dtos;

public static class RestaurantMapping
{
    public static RestaurantDto ToDto(this Restaurant r)
        => new RestaurantDto(r.Id, r.Name, r.Area, r.DeliveryFeeEtb);
}
```

### Confirmation
`RestaurantDto` exposes only `Id`, `Name`, `Area`, and `DeliveryFeeEtb`. Sensitive internal fields (`OwnerPhone` and `CommissionRate`) exist on the `Restaurant` entity only and are never serialised into any HTTP response.

---

## Exercise 3 — Seed 12 Realistic Restaurants (Unevenly Distributed)

Distribution across the four Addis Ababa areas: **Bole (5)**, **Piassa (3)**, **Kazanchis (2)**, **Megenagna (2)**.

**`Data/SeedData.cs`**
```csharp
using AddisEats.Api.Models;

namespace AddisEats.Api.Data;

public static class SeedData
{
    public static List<Restaurant> Restaurants { get; } = new()
    {
        new Restaurant { Id = 1,  Name = "Yod Abyssinia",            Area = "Bole",      DeliveryFeeEtb = 50m, OwnerPhone = "+251911100001", CommissionRate = 0.15m },
        new Restaurant { Id = 2,  Name = "Kategna Restaurant",       Area = "Bole",      DeliveryFeeEtb = 45m, OwnerPhone = "+251911100002", CommissionRate = 0.12m },
        new Restaurant { Id = 3,  Name = "Habesha 2000",             Area = "Bole",      DeliveryFeeEtb = 55m, OwnerPhone = "+251911100003", CommissionRate = 0.15m },
        new Restaurant { Id = 4,  Name = "Effoi Pizza",              Area = "Bole",      DeliveryFeeEtb = 50m, OwnerPhone = "+251911100004", CommissionRate = 0.10m },
        new Restaurant { Id = 5,  Name = "Sishu Burger",             Area = "Bole",      DeliveryFeeEtb = 50m, OwnerPhone = "+251911100005", CommissionRate = 0.12m },
        new Restaurant { Id = 6,  Name = "Castelli Restaurant",      Area = "Piassa",    DeliveryFeeEtb = 70m, OwnerPhone = "+251911100006", CommissionRate = 0.14m },
        new Restaurant { Id = 7,  Name = "Addis Ababa Restaurant",   Area = "Piassa",    DeliveryFeeEtb = 60m, OwnerPhone = "+251911100007", CommissionRate = 0.12m },
        new Restaurant { Id = 8,  Name = "Tomoca Bistro",            Area = "Piassa",    DeliveryFeeEtb = 55m, OwnerPhone = "+251911100008", CommissionRate = 0.10m },
        new Restaurant { Id = 9,  Name = "Fendika Cultural Kitchen", Area = "Kazanchis", DeliveryFeeEtb = 65m, OwnerPhone = "+251911100009", CommissionRate = 0.15m },
        new Restaurant { Id = 10, Name = "Lucy Ethiopian Kitchen",   Area = "Kazanchis", DeliveryFeeEtb = 60m, OwnerPhone = "+251911100010", CommissionRate = 0.13m },
        new Restaurant { Id = 11, Name = "Dashen Traditional",       Area = "Megenagna", DeliveryFeeEtb = 75m, OwnerPhone = "+251911100011", CommissionRate = 0.12m },
        new Restaurant { Id = 12, Name = "Megenagna Tibs House",     Area = "Megenagna", DeliveryFeeEtb = 70m, OwnerPhone = "+251911100012", CommissionRate = 0.11m }
    };

    public static List<MenuItem> MenuItems { get; } = new()
    {
        new MenuItem { Id = 1, RestaurantId = 1, Name = "Doro Wat",          Category = "Traditional", PriceEtb = 420m },
        new MenuItem { Id = 2, RestaurantId = 1, Name = "Beyaynetu",         Category = "Fasting",     PriceEtb = 290m },
        new MenuItem { Id = 3, RestaurantId = 1, Name = "Kitfo Special",     Category = "Traditional", PriceEtb = 510m },
        new MenuItem { Id = 4, RestaurantId = 2, Name = "Shekla Tibs",       Category = "Grill",       PriceEtb = 480m },
        new MenuItem { Id = 5, RestaurantId = 4, Name = "Berbere Margherita",Category = "Pizza",       PriceEtb = 360m },
        new MenuItem { Id = 6, RestaurantId = 6, Name = "Tagliatelle Ragù",  Category = "Pasta",       PriceEtb = 490m }
        // Note: Restaurant Id = 12 intentionally has 0 menu items to verify the empty 200 [] case in Exercise 6
    };
}
```

---

## Exercise 4 — `IRestaurantService` & `RestaurantService` (Scoped DI)

**`Services/IRestaurantService.cs`**
```csharp
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public interface IRestaurantService
{
    IReadOnlyList<Restaurant> Search(string? area, int page, int limit);
    Restaurant? GetById(int id);
    int CountAll(string? area);
}
```

**`Services/RestaurantService.cs`**
```csharp
using AddisEats.Api.Data;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class RestaurantService : IRestaurantService
{
    private readonly List<Restaurant> _all = SeedData.Restaurants;

    public IReadOnlyList<Restaurant> Search(string? area, int page, int limit)
    {
        int safePage = page < 1 ? 1 : page;
        int safeLimit = limit < 1 ? 20 : limit;

        return _all
            .Where(r => r.IsActive)
            .Where(r => area == null || r.Area == area)
            .OrderBy(r => r.Name)
            .Skip((safePage - 1) * safeLimit)
            .Take(safeLimit)
            .ToList();
    }

    public Restaurant? GetById(int id)
        => _all.FirstOrDefault(r => r.Id == id);

    public int CountAll(string? area)
        => _all.Count(r => r.IsActive && (area == null || r.Area == area));
}
```

**`Program.cs` (Scoped Registration)**
```csharp
builder.Services.AddScoped<IRestaurantService, RestaurantService>();
```

---

## Exercise 5 — `GET /api/v1/restaurants` with Filtering & Paging

**`Controllers/RestaurantsController.cs`**
```csharp
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class RestaurantsController : ControllerBase
{
    private readonly IRestaurantService _service;
    private readonly IMenuService _menu;

    public RestaurantsController(IRestaurantService service, IMenuService menu)
    {
        _service = service;
        _menu = menu;
    }

    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] string? area,
        [FromQuery] int page = 1,
        [FromQuery] int limit = 20)
    {
        var results = _service.Search(area, page, limit)
            .Select(r => r.ToDto())
            .ToList();

        return Ok(new { data = results, page, pageSize = limit });
    }

    [HttpGet("{id}")]
    public IActionResult GetOne(int id)
    {
        var found = _service.GetById(id);
        if (found is null)
        {
            return NotFound();
        }

        return Ok(found.ToDto());
    }
}
```

### Paging Verification (`limit = 5`)

**`GET /api/v1/restaurants?page=1&limit=5` (200 OK)**
```json
{
  "data": [
    { "id": 7,  "name": "Addis Ababa Restaurant",   "area": "Piassa",    "deliveryFeeEtb": 60 },
    { "id": 6,  "name": "Castelli Restaurant",      "area": "Piassa",    "deliveryFeeEtb": 70 },
    { "id": 11, "name": "Dashen Traditional",       "area": "Megenagna", "deliveryFeeEtb": 75 },
    { "id": 4,  "name": "Effoi Pizza",              "area": "Bole",      "deliveryFeeEtb": 50 },
    { "id": 9,  "name": "Fendika Cultural Kitchen", "area": "Kazanchis", "deliveryFeeEtb": 65 }
  ],
  "page": 1,
  "pageSize": 5
}
```

**`GET /api/v1/restaurants?page=2&limit=5` (200 OK — differs from Page 1)**
```json
{
  "data": [
    { "id": 3,  "name": "Habesha 2000",         "area": "Bole",      "deliveryFeeEtb": 55 },
    { "id": 2,  "name": "Kategna Restaurant",   "area": "Bole",      "deliveryFeeEtb": 45 },
    { "id": 10, "name": "Lucy Ethiopian Kitchen","area": "Kazanchis","deliveryFeeEtb": 60 },
    { "id": 12, "name": "Megenagna Tibs House", "area": "Megenagna", "deliveryFeeEtb": 70 },
    { "id": 5,  "name": "Sishu Burger",         "area": "Bole",      "deliveryFeeEtb": 50 }
  ],
  "page": 2,
  "pageSize": 5
}
```

---

## Exercise 6 — `GET /api/v1/restaurants/{id}/menu` (404 vs. 200 Empty Array)

**`Models/MenuItem.cs`**
```csharp
namespace AddisEats.Api.Models;

public class MenuItem
{
    public int Id { get; init; }
    public int RestaurantId { get; init; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal PriceEtb { get; set; }
}
```

**`Models/Dtos/MenuItemDto.cs` & `Models/Dtos/MenuItemMapping.cs`**
```csharp
namespace AddisEats.Api.Models.Dtos;

public record MenuItemDto(int Id, string Name, string Category, decimal PriceEtb);

public static class MenuItemMapping
{
    public static MenuItemDto ToDto(this Models.MenuItem m)
        => new MenuItemDto(m.Id, m.Name, m.Category, m.PriceEtb);
}
```

**`Services/IMenuService.cs` & `Services/MenuService.cs`**
```csharp
using AddisEats.Api.Data;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public interface IMenuService
{
    IReadOnlyList<MenuItem> ForRestaurant(int restaurantId, string? category);
}

public class MenuService : IMenuService
{
    private readonly List<MenuItem> _items = SeedData.MenuItems;

    public IReadOnlyList<MenuItem> ForRestaurant(int restaurantId, string? category)
        => _items
            .Where(m => m.RestaurantId == restaurantId)
            .Where(m => category == null || m.Category == category)
            .OrderBy(m => m.Name)
            .ToList();
}
```

Register in `Program.cs`:
```csharp
builder.Services.AddScoped<IMenuService, MenuService>();
```

Add action to **`Controllers/RestaurantsController.cs`**:
```csharp
[HttpGet("{id}/menu")]
public IActionResult GetMenu(int id, [FromQuery] string? category)
{
    if (_service.GetById(id) is null)
    {
        return NotFound(); // 404 — restaurant does not exist
    }

    var items = _menu.ForRestaurant(id, category)
        .Select(m => m.ToDto())
        .ToList();

    return Ok(items); // 200 — empty array [] if no menu items exist
}
```

### Observed Outcomes
- `GET /api/v1/restaurants/9999/menu` → **`404 Not Found`**
- `GET /api/v1/restaurants/12/menu` → **`200 OK`** with `[]`

### One-Line Explanation
`404 Not Found` means the parent restaurant itself does not exist, whereas `200 OK` with `[]` means the restaurant exists and truthfully has zero menu items matching the query.

---

## Exercise 7 — `AddisEats.Api.http` Test Suite

**`AddisEats.Api.http`**
```http
@host = http://localhost:5217

### 1. All restaurants (default paging)
GET {{host}}/api/v1/restaurants

### 2. Filtered by area and paged (limit=5)
GET {{host}}/api/v1/restaurants?area=Bole&page=1&limit=5

### 3. Nested menu for a valid restaurant
GET {{host}}/api/v1/restaurants/1/menu

### 4. The 404 case (non-existent restaurant)
GET {{host}}/api/v1/restaurants/9999
```

Commit to Git:
```bash
git add AddisEats.Api.http
git commit -m "Add AddisEats.Api.http with 4 test requests including 404"
```

---

## Exercise 8 — CORS Configuration & React Frontend Integration

**`Program.cs` (Complete Wiring with CORS Before `MapControllers`)**
```csharp
using AddisEats.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IRestaurantService, RestaurantService>();
builder.Services.AddScoped<IMenuService, MenuService>();

builder.Services.AddCors(o => o.AddPolicy("frontend", p =>
    p.WithOrigins("http://localhost:5173") // Module 3 React / Vite dev server
     .AllowAnyHeader()
     .AllowAnyMethod()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("frontend"); // Must come BEFORE MapControllers()
app.MapControllers();

app.Run();
```

### Pointing the Module 3 React Frontend at `AddisEats.Api`
In your Module 3 React app (running on `http://localhost:5173`), point your restaurant fetch call to the running API:

```tsx
const response = await fetch("http://localhost:5217/api/v1/restaurants?page=1&limit=5");
const json = await response.json();
setRestaurants(json.data);
```

### Verification Checklist (Before Taking Your Screenshot)
1. Start the API with `dotnet run` (listening on `http://localhost:5217`).
2. Start your Module 3 React app (`npm run dev` on `http://localhost:5173`).
3. Confirm in Browser DevTools → **Network** that `GET http://localhost:5217/api/v1/restaurants` returns **`200 OK`** with the response header `Access-Control-Allow-Origin: http://localhost:5173`.
4. Save your screenshot of the rendered restaurant list in the React UI (e.g., `docs/react-restaurants-screenshot.png`) and reference it in your repo README:
   ```markdown
   ![Addis Eats React Frontend Rendering Live API Data](docs/react-restaurants-screenshot.png)
   ```