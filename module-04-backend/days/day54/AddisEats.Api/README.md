# AddisEats.Api — Addis Eats Menu API

An **ASP.NET Core 8 Web API** built for **Day 54 (Framework Foundations)**. It exposes menu endpoints via a controller, resolves `MenuService` through Scoped Dependency Injection behind `IMenuService`, binds pagination and price-filtering defaults from `appsettings.json` via `IOptions<MenuOptions>`, and publishes interactive OpenAPI documentation with Swagger.

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

---

## Setup & Running

1. Navigate to the project folder and start the API with hot reload:

   ```bash
   cd AddisEats.Api
   dotnet watch run
   ```

   *(Or run once with `dotnet run`.)*

2. Check the terminal output for the local URL (for example, `http://localhost:5217`).
3. Open Swagger UI in your browser:

   ```text
   http://localhost:5217/swagger
   ```

---

## Architecture & Key Concepts

- **Two-Half `Program.cs`**
  - Before `builder.Build()`: registers `MenuOptions` (`Configure<MenuOptions>`), `IMenuService` (`AddScoped`), controllers, and Swagger.
  - After `builder.Build()`: configures the HTTP middleware pipeline (`UseSwagger`, `UseSwaggerUI`, `UseHttpsRedirection`, `UseAuthorization`, `MapControllers`).
- **Dependency Injection (`Scoped`)**
  - `MenuController` asks for `IMenuService` and `IOptions<MenuOptions>` in its constructor.
  - `builder.Services.AddScoped<IMenuService, MenuService>();` creates one `MenuService` per HTTP request.
  - **Common Trap:** Forgetting `AddScoped<IMenuService, MenuService>()` compiles without errors, then throws `InvalidOperationException` on the first request naming `IMenuService`.
- **Options Binding (`appsettings.json` -> `MenuOptions`)**
  - `"Menu:DefaultPageSize": 10` and `"Menu:MaxPriceEtb": 500` are strongly typed via `IOptions<MenuOptions>` so typos become compile-time errors.
- **LINQ Pagination & Filtering**
  - `MenuService.GetMenu` chains `.Where(...)`, `.OrderBy(...)`, `.ThenBy(...)`, `.Skip(...)`, `.Take(...)`, and `.ToList()`.

---

## Endpoints & Swagger Test Cases

### 1. `GET /api/v1/menu`
Returns a paginated, price-filtered list of menu items ordered by price ascending.

**Query Parameters (all optional):**
- `category` (`string?`) — e.g. `Mains`, `Breakfast`, `Drinks`, `Sides` (case-insensitive)
- `maxPrice` (`decimal?`) — overrides `Menu:MaxPriceEtb` from `appsettings.json` (defaults to `500`)
- `page` (`int`, default `1`)
- `pageSize` (`int?`) — overrides `Menu:DefaultPageSize` from `appsettings.json` (defaults to `10`)

**Tests to run in Swagger ("Try it out"):**
- **Default request:** `GET /api/v1/menu` -> `200 OK` with 10 items (`page: 1`, `pageSize: 10`, `maxPriceEtb: 500`).
- **Second page:** `GET /api/v1/menu?page=2` -> `200 OK` with the remaining 2 items (`Doro Wat` at `320.00`, `Kitfo Special` at `450.00`).
- **Category filter:** `GET /api/v1/menu?category=Mains` -> `200 OK` with 3 `Mains` items sorted by price (`180`, `320`, `450`).
- **Category + price filter:** `GET /api/v1/menu?category=Drinks&maxPrice=50` -> `200 OK` with `Spiced Tea` (`35`) and `Buna (Ethiopian Coffee)` (`45`).
- **Invalid query parameters:** `GET /api/v1/menu?page=0` -> `400 Bad Request`.

---

### 2. `GET /api/v1/menu/{id}`
Returns a single menu item by ID.

**Tests to run in Swagger ("Try it out"):**
- **Existing ID:** `GET /api/v1/menu/2` -> `200 OK` with:
  ```json
  {
    "id": 2,
    "name": "Kitfo Special",
    "category": "Mains",
    "priceEtb": 450
  }
  ```
- **Missing ID (404 case):** `GET /api/v1/menu/999` -> `404 Not Found`.
- **Non-integer ID:** `GET /api/v1/menu/abc` -> `400 Bad Request` (handled automatically by `[ApiController]` model binding).

---

## Git Notes

- `bin/` and `obj/` are excluded in `.gitignore` and must never be committed.
- `Properties/launchSettings.json` is for local development ports only.