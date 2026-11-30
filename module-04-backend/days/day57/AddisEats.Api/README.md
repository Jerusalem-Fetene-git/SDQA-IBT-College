# AddisEats.Api — Addis Eats Capstone API (Day 57)

The **Addis Eats** REST API built in **ASP.NET Core 8 Web API**, updated after the **Day 57 REST API Design Review**. All routes follow plural-noun resource naming, URL-path versioning (`/api/v1/...`), offset pagination, whitelisted sorting, consistent RFC 7807 `ProblemDetails` error bodies, and a documented Error Catalogue.

---

## Quick Start

```bash
cd AddisEats.Api
dotnet watch run
```

Open Swagger UI in your browser at the HTTP port shown in your terminal (e.g. `http://localhost:5217/swagger`).

---

## Addis Eats API Specification (Route Table)

| Method & path | Purpose | Success | Failures |
| :--- | :--- | :--- | :--- |
| `GET /api/v1/restaurants` | List active restaurants, filtered, sorted, and paged | `200 OK` | `400` |
| `GET /api/v1/restaurants/{id:int}` | Get one restaurant (`RestaurantDto`) | `200 OK` | `404` |
| `GET /api/v1/restaurants/{id:int}/menu` | Get one restaurant's menu (optional `?category=`) | `200 OK` | `404` |
| `POST /api/v1/orders` | Place an order (`Location` header returned) | `201 Created` | `400`, `404`, `409`, `422` |
| `GET /api/v1/orders/{id:int}` | Read one order (`OrderDto`) | `200 OK` | `401`*, `403`*, `404` |
| `PATCH /api/v1/orders/{id:int}/status` | Update an order's status | `200 OK` | `400`, `401`*, `403`*, `404`, `409` |
| `DELETE /api/v1/orders/{id:int}` | Cancel an order (empty body) | `204 No Content` | `401`*, `403`*, `404`, `409` |
| `POST /api/v1/auth/login` | Obtain a JWT token *(scheduled Day 61)* | `200 OK` | `400`, `401` |

*\*Auth failure codes (`401`, `403`) take effect when JWT authentication is wired in on Day 61.*

---

## REST Design Decisions

- **Versioning:** URL path (`/api/v1/...`) across the entire API. Additive fields are backwards-compatible; breaking removals/renames increment the version.
- **Pagination:** Offset paging (`?page=1&limit=20`, capped at `limit <= 100`) returning `{ data, page, pageSize, total }`.
- **Filtering & Sorting:**
  - Single or multi-value filters via query keys (`?area=Bole`, `?areas=Bole&areas=Piassa`, `?maxFeeEtb=55`).
  - Whitelisted `sort` values: `name`, `-name`, `deliveryFeeEtb`, `-deliveryFeeEtb`. Invalid `sort` values are rejected with `400 Bad Request`.
  - Empty query matches (e.g. `?area=Adama` or an existing restaurant with no menu items) return **`200 OK` with `[]`**, never `404`.
- **Non-CRUD Operations:**
  - Order cancellation/progress uses `PATCH /api/v1/orders/{id}/status` (preferred state transition) or `DELETE /api/v1/orders/{id}` (`204 No Content`).
  - `POST /api/v1/auth/login` is explicitly documented as a non-CRUD action verb because authentication issues a token rather than creating a persistent resource.

---

## Error Catalogue

Every error returns RFC 7807 `ProblemDetails` (`application/problem+json`) with a machine-readable `code` and a human-readable `title`/`detail`:

| Code | Status | When | Message to the client |
| :--- | :--- | :--- | :--- |
| `VALIDATION_FAILED` | `400` | A field or query parameter is missing, malformed, or out of range | Names the field and the rule |
| `RESTAURANT_NOT_FOUND` | `404` | The restaurant ID does not exist | `"The restaurant was not found."` |
| `ORDER_NOT_FOUND` | `404` | The order ID does not exist | `"The order was not found."` |
| `RESTAURANT_CLOSED` | `409` | Ordering from a closed or inactive restaurant | `"This restaurant is closed."` |
| `ORDER_ALREADY_DELIVERED` | `409` | Updating or cancelling a delivered order | `"This order cannot be cancelled or modified after delivery."` |
| `AMOUNT_INVALID` | `422` | A zero or negative quantity or ETB amount | `"Quantity must be at least 1 and ETB amounts must be above zero."` |
| `PAYMENT_DECLINED` | `402` | TeleBirr refused the charge | `"The payment was declined."` |

---

## Verifying in Swagger

1. `GET /api/v1/restaurants?sort=ownerPhone` -> `400 Bad Request` (`ValidationProblem`).
2. `GET /api/v1/restaurants?area=Adama` -> `200 OK` with `data: []`, `total: 0`.
3. `GET /api/v1/restaurants/12/menu` -> `200 OK` with `[]` (restaurant exists, no items).
4. `GET /api/v1/restaurants/9999/menu` -> `404 Not Found` (`RESTAURANT_NOT_FOUND`).
5. `POST /api/v1/orders` with `qty: 0` -> `422 Unprocessable Entity` (`AMOUNT_INVALID`).
6. `POST /api/v1/orders` with valid body -> `201 Created` + `Location` header.
7. `PATCH /api/v1/orders/1/status` with `{ "status": "Delivered" }` -> `200 OK`, then `DELETE /api/v1/orders/1` -> `409 Conflict` (`ORDER_ALREADY_DELIVERED`).