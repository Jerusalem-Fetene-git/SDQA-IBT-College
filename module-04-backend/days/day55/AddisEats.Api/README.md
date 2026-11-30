# AddisEats.Api — Addis Eats Capstone API (Day 55)

The **Addis Eats** backend API built in **ASP.NET Core 8** starting at the **Day 55 Checkpoint**. It serves seeded Addis Ababa restaurant data over versioned REST endpoints using clean separation of concerns: thin controllers, scoped services behind interfaces, separate domain entities vs. DTO records, deterministic LINQ pagination, and Swagger/OpenAPI documentation.

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

---

## Quick Start (Clean Clone)

```bash
git clone <your-repo-url>
cd AddisEats.Api
dotnet run
```

For hot reload while developing:

```bash
dotnet watch run
```

Open Swagger UI in your browser using the HTTP port printed by `dotnet run` (e.g., `http://localhost:5217/swagger`).

---

## Project Architecture

```text
AddisEats.Api/
├── Controllers/
│   └── RestaurantsController.cs   # HTTP binding, delegation, DTO mapping, status codes
├── Services/
│   ├── IRestaurantService.cs      # Service contract (registered Scoped)
│   └── RestaurantService.cs       # LINQ filtering, sorting, paging, lookup
├── Models/
│   ├── Restaurant.cs              # Internal entity (includes OwnerPhone, CommissionRate)
│   └── Dtos/
│       ├── RestaurantDto.cs       # Public HTTP contract record
│       └── RestaurantMapping.cs   # Explicit ToDto() extension method
├── Data/
│   └── SeedData.cs                # 12 realistic restaurants across 4 Addis Ababa areas
├── AddisEats.Api.http             # Version-controlled HTTP test requests
└── Program.cs                     # DI registrations, CORS, Swagger, middleware pipeline
```

### Design Rules Applied
- **Entities vs. DTOs:** `Restaurant` stores internal fields (`OwnerPhone`, `CommissionRate`, `IsActive`). Controllers always map via `.ToDto()` to `RestaurantDto` so private fields never leak into JSON responses.
- **Nullability Drives Status Codes:** `IRestaurantService.GetById(int id)` returns `Restaurant?`, forcing `RestaurantsController.GetOne` to return `404 Not Found` explicitly when absent.
- **Order Before Paging:** `RestaurantService.Search` calls `.OrderBy(r => r.Name)` before `.Skip((page - 1) * limit).Take(limit)`.
- **CORS Order:** `app.UseCors("frontend")` is placed before `app.MapControllers()` to support the Module 3 Vite frontend on `http://localhost:5173`.

---

## Endpoints

### 1. `GET /api/v1/restaurants`
Returns a paginated list of active restaurants as `RestaurantDto` objects.

**Query Parameters (optional):**
- `area` (`string?`) — e.g. `Bole`, `Kazanchis`, `Piassa`, `Megenagna` (case-insensitive)
- `page` (`int`, default `1`)
- `limit` (`int`, default `20`, max `100`)

**Example Response (`200 OK`):**
```json
{
  "data": [
    {
      "id": 4,
      "name": "2000 Habesha",
      "area": "Bole",
      "deliveryFeeEtb": 55.00
    }
  ],
  "page": 1,
  "pageSize": 20
}
```

### 2. `GET /api/v1/restaurants/{id}`
Returns a single restaurant DTO or `404 Not Found`.

- `GET /api/v1/restaurants/1` -> `200 OK` with `RestaurantDto`
- `GET /api/v1/restaurants/9999` -> `404 Not Found`

---

## Six Swagger Verification Checks (Slide 21)

After starting `dotnet run`, open `/swagger` and verify:
1. **Every route appears:** `GET /api/v1/restaurants` and `GET /api/v1/restaurants/{id}` are listed.
2. **Parameters are documented:** `area`, `page` (`1`), and `limit` (`20`) appear as optional query parameters with defaults.
3. **Response shape is right:** Neither `ownerPhone` nor `commissionRate` appears in any schema or response.
4. **Happy path works:** `GET /api/v1/restaurants` returns `200` with all 12 seeded restaurants.
5. **404 works honestly:** `GET /api/v1/restaurants/9999` returns `404 Not Found` (not `200` or `500`).
6. **Filter & paging work:** `?area=Bole` returns 4 items; `?page=1&limit=5` and `?page=2&limit=5` return distinct pages.

---

## Testing from Terminal (`curl`) or `.http`

Run requests directly from `AddisEats.Api.http` in VS Code / Rider, or via `curl`:

```bash
# List all 12 restaurants
curl http://localhost:5217/api/v1/restaurants

# Filter by area and page
curl "http://localhost:5217/api/v1/restaurants?area=Bole&page=1&limit=5"

# Verify 404 status code
curl -o /dev/null -s -w "%{http_code}\n" http://localhost:5217/api/v1/restaurants/9999
```

---

## Git Commit Workflow

```bash
git status
git add .
git commit -m "Implement restaurants list and detail endpoints with DTO mapping"
git push -u origin main
```