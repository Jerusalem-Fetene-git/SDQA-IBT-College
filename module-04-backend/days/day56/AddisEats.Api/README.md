# AddisEats.Api — Addis Eats Capstone API (Day 56)

The **Addis Eats** backend API built in **ASP.NET Core 8 Web API**, extended for **Day 56 (Routing & Controllers)**. Building directly on Day 55, this update adds `:int` route constraints, a bound `RestaurantQuery` object with multi-area filtering and `PagedResult<T>` responses, typed `ActionResult<T>` return types for Swagger schemas, `OrdersController` with `201 Created` (`CreatedAtAction`), and global JSON serialization settings.

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

---

## Running the API

```bash
cd AddisEats.Api
dotnet watch run
```

Open Swagger UI in your browser at the HTTP port shown in the terminal (for example, `http://localhost:5217/swagger`).

---

## What Was Added in Day 56

### 1. Route Constraints (`{id:int}`)
- `RestaurantsController.GetOne` and `OrdersController.GetOne` use `[HttpGet("{id:int}")]`.
- Requests such as `GET /api/v1/restaurants/abc` or `GET /api/v1/orders/abc` are rejected at the routing layer with **`404 Not Found`** (not `400`) before any controller code runs.

### 2. Bound Query Object (`RestaurantQuery`)
- Collapses loose query parameters into `[FromQuery] RestaurantQuery q`:
  - `Area` (`string?`) — single area filter (e.g. `?area=Bole`)
  - `Areas` (`List<string>`, initialized with `new()`) — multi-area filter via repeated keys (`?areas=Bole&areas=Piassa`)
  - `MaxFeeEtb` (`decimal?`) — nullable so omitted (`null`) means "no filter", distinguishing it from `0` (free delivery only)
  - `Page` (`int`, default `1`) and `Limit` (`int`, default `20`)

### 3. Typed Responses (`ActionResult<T>` & `PagedResult<T>`)
- `RestaurantsController.GetOne` returns `ActionResult<RestaurantDto>`, allowing Swagger to display the full `RestaurantDto` schema automatically.
- `RestaurantsController.GetAll` returns `ActionResult<PagedResult<RestaurantDto>>` with `{ data, page, pageSize, total }`.

### 4. `OrdersController` (`GET` & `POST`)
- `GET /api/v1/orders/{id:int}` — returns `200 OK` with `OrderDto` or `404 Not Found`.
- `POST /api/v1/orders` — creates an order via `IOrderService.Place(req)` and returns `201 Created` with a `Location` header via `CreatedAtAction(nameof(GetOne), new { id = order.Id }, order.ToDto())`.
- Uses `nameof(GetOne)` instead of a hard-coded string to prevent runtime `500` errors after order creation.

### 5. JSON Serialization Options (`Program.cs`)
- `PropertyNamingPolicy = JsonNamingPolicy.CamelCase` (`deliveryFeeEtb`)
- `DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull` (omits `deliveryNote` when `null`)
- `JsonStringEnumConverter` (serializes `OrderStatus` as `"Placed"` instead of `0`)

---

## Route Table

| Method | Route | Description | Success | Failure |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/restaurants` | List active restaurants (filtered & paged) | `200 OK` (`PagedResult<RestaurantDto>`) | `400 Bad Request` |
| `GET` | `/api/v1/restaurants/{id:int}` | Get a single restaurant by integer ID | `200 OK` (`RestaurantDto`) | `404 Not Found` |
| `GET` | `/api/v1/orders/{id:int}` | Get a single order by integer ID | `200 OK` (`OrderDto`) | `404 Not Found` |
| `POST` | `/api/v1/orders` | Create a new order | `201 Created` (`OrderDto` + `Location`) | `400 Bad Request` |

---

## Verification Checklist (Swagger & `.http`)

1. **Failed route constraint:** Call `GET /api/v1/restaurants/abc` -> returns **`404 Not Found`**.
2. **Multi-area & fee query:** Call `GET /api/v1/restaurants?areas=Bole&areas=Piassa&maxFeeEtb=55` -> returns matching restaurants + `total` count.
3. **Swagger schema:** Inspect `GET /api/v1/restaurants/{id}` in Swagger -> displays the `RestaurantDto` schema (without `ownerPhone` or `commissionRate`).
4. **Create order (`201` + omitted null + string enum):**
   - `POST /api/v1/orders` with `{ "restaurantId": 1, "area": "Bole", "qty": 2 }`
   - Verify status **`201 Created`**, `Location: .../api/v1/orders/1`, `"status": "Placed"`, and `"deliveryNote"` is omitted completely.
5. **Read created order:** Call `GET /api/v1/orders/1` -> returns **`200 OK`** with the created order.
6. **Binding failure check:** Call `GET /api/v1/restaurants?page=abc` -> `[ApiController]` automatically returns **`400 Bad Request`** (`ProblemDetails`).

---

## Git Commit Workflow

```bash
git status
git add .
git commit -m "Add route constraints, RestaurantQuery, OrdersController, and JSON options"
git push
```