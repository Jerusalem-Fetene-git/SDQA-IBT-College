# Addis Eats API — Week 13 Authorization & Protected Routes

Implementation of role-based, policy-based, and resource-based authorization (OWASP API1:2023 / IDOR protection) for the **Addis Eats** backend API (.NET / C#).

---

## Exercise 1 — Permission Matrix

Every endpoint in the API mapped to its exact access rules before writing attributes or handlers:

| Endpoint | Operation | Anonymous | Customer | Restaurant | Courier |
| :--- | :--- | :---: | :---: | :---: | :---: |
| `POST /api/auth/register` | Register account | Yes | Yes | Yes | Yes |
| `POST /api/auth/login` | Log in & issue JWT | Yes | Yes | Yes | Yes |
| `GET /health` | Health check | Yes | Yes | Yes | Yes |
| `GET /api/restaurants` | Browse restaurants | Yes | Yes | Yes | Yes |
| `GET /api/restaurants/{id}/menu` | Browse restaurant menu | Yes | Yes | Yes | Yes |
| `POST /api/restaurants/{restaurantId}/menu-items` | Create menu item | No | No | Own restaurant (Verified) | No |
| `PUT /api/restaurants/{restaurantId}/menu-items/{itemId}` | Edit menu item | No | No | Own restaurant (Verified) | No |
| `POST /api/orders` | Place an order | No | Yes | No | No |
| `GET /api/orders/{id}` | Read an order | No | Own only | Own restaurant | Assigned only |
| `POST /api/orders/{id}/cancel` | Cancel an order | No | Own only | Own restaurant | No |
| `PATCH /api/orders/{id}/status` | Update order status | No | No | Own restaurant | Assigned only |
| `GET /api/orders/{id}/payment` | View payment detail | No | Own only | Own restaurant | No |

> **Design Note on `404` vs `403`:** Resource endpoints load the entity first and return `404 Not Found` if it does not exist, then run `IAuthorizationService.AuthorizeAsync(...)` and return `403 Forbidden` (`Forbid()`) if unauthorized.  
> **Design Note on Delivered Orders:** Attempting to cancel an already-delivered order is rejected inside the `Cancel` resource check (returning `403 Forbidden`).

---

## Exercise 2 — Controller-Level `[Authorize]` & Explicit `[AllowAnonymous]`

- `[Authorize]` is applied at the **controller level** on `RestaurantsController` and `OrdersController` so that protection is the default rather than opt-in.
- `[AllowAnonymous]` is explicitly placed on genuinely public endpoints:
  - `AuthController`: `POST /api/auth/login`, `POST /api/auth/register`
  - `RestaurantsController`: `GET /api/restaurants`, `GET /api/restaurants/{id}/menu`
  - Minimal API `GET /health` via `.AllowAnonymous()`

---

## Exercise 3 — `FallbackPolicy` Audit

Added in `Program.cs`:

```csharp
o.FallbackPolicy = new AuthorizationPolicyBuilder()
    .RequireAuthenticatedUser()
    .Build();
```

### Endpoints that unexpectedly started returning `401 Unauthorized` & Decisions

| Endpoint | Behavior after `FallbackPolicy` | Decision |
| :--- | :--- | :--- |
| `GET /health` | Started returning `401` (minimal API had no auth metadata) | **Keep public** — added `.AllowAnonymous()` so uptime probes work without a token. |
| `POST /api/auth/login` | Would return `401` if `[AllowAnonymous]` was omitted | **Keep public** — `[AllowAnonymous]` required so unauthenticated users can log in. |
| `POST /api/auth/register` | Would return `401` if `[AllowAnonymous]` was omitted | **Keep public** — `[AllowAnonymous]` required for sign-up. |
| `GET /api/orders/{id}/payment` | Returned `401` for unauthenticated requests (previously forgot `[Authorize]`) | **Keep protected** — `FallbackPolicy` caught a real missing-auth security hole; controller `[Authorize]` + resource handler added. |
| `GET /swagger/index.html` | Unaffected (`200 OK`) | **Correct** — `UseSwagger()` / `UseSwaggerUI()` middleware runs before `UseAuthorization()`. |

---

## Exercise 4 — Menu Creation Role Protection (`403` vs `401`)

Menu creation (`POST /api/restaurants/{restaurantId}/menu-items`) was first protected with `[Authorize(Roles = "Restaurant")]` (and subsequently upgraded to `[Authorize(Policy = "VerifiedRestaurant")]` in Exercise 7).

- **Test Performed:** Called `POST /api/restaurants/1/menu-items` using a valid **Courier** JWT (`ClaimTypes.Role = "Courier"`).
- **Observed Response:** `HTTP/1.1 403 Forbidden` (not `401 Unauthorized`), preventing an infinite token-refresh loop on the client.

---

## Exercise 5 — `OrderOwnerHandler` & Cross-Customer IDOR Verification

Implemented `Authorization/OrderOwnerHandler.cs` (`AuthorizationHandler<OperationAuthorizationRequirement, Order>`), registered it in `Program.cs`, and injected `IAuthorizationService` into `OrdersController.GetOne(int id)`.

- **Setup:**
  - Customer 1 (**Almaz**, `sub = 1`) owns Order `91`.
  - Customer 2 (**Dawit**, `sub = 2`) owns Order `92`.
- **Recorded Responses:**
  1. **Almaz calls `GET /api/orders/91`** -> `200 OK` (returns Almaz's order JSON).
  2. **Dawit calls `GET /api/orders/91`** -> `403 Forbidden` (empty body, `Forbid()` executed because `OrderOwnerHandler` did not call `ctx.Succeed(req)`).
  3. **Dawit calls `GET /api/orders/92`** -> `200 OK` (returns Dawit's order JSON).
  4. **Almaz calls `GET /api/orders/92`** -> `403 Forbidden` (cross-account BOLA/IDOR blocked).

---

## Exercise 6 — Multi-Handler Order Authorization (Customer + Restaurant + Courier)

Added `OrderRestaurantHandler` (and `OrderCourierHandler` for assigned couriers, plus `RestaurantOwnerHandler` for menu management):

- Each handler checks **only its own rule** (`IsInRole("Customer")`, `IsInRole("Restaurant")`, or `IsInRole("Courier")`).
- When a handler's rule does not match, it **stays silent** (`return Task.CompletedTask;`) without calling `ctx.Fail()`.
- Because ASP.NET Core passes the requirement if **any** registered handler calls `ctx.Succeed(req)`, Almaz (`Customer`) can read Order `91`, the owning restaurant (`Restaurant`) can also read Order `91`, and the assigned courier (`Courier`) can read Order `91` — without interfering with one another, and without a single `if-else` chain across roles.

---

## Exercise 7 — `VerifiedRestaurant` Policy

Registered in `Program.cs`:

```csharp
o.AddPolicy("VerifiedRestaurant", p => p
    .RequireRole("Restaurant")
    .RequireClaim("verified", "true"));
```

Applied to menu creation and editing endpoints with `[Authorize(Policy = "VerifiedRestaurant")]`.

**Why this cannot be an `[Authorize(Roles = ...)]` attribute:**
`[Authorize(Roles = "...")]` only checks `ClaimTypes.Role` with OR logic (`"A,B"`) and cannot express an AND condition or evaluate non-role claims such as `"verified" = "true"`.

---

## Exercise 8 — Swagger `401` and `403` Documentation

Every protected endpoint explicitly declares:
- `[ProducesResponseType(StatusCodes.Status401Unauthorized)]` (for missing, expired, or invalid JWTs)
- `[ProducesResponseType(StatusCodes.Status403Forbidden)]` (for role, policy, or resource-ownership failures)

Verified in Swagger UI (`/swagger`):
- Public endpoints (`login`, `register`, `browse restaurants`, `browse menu`) show `200`/`201` (no `401`/`403`).
- Role/policy/resource-protected endpoints (`orders/*`, `menu-items/*`) display both `401 Unauthorized` and `403 Forbidden` under **Responses**, and Swagger includes the **Authorize** Bearer JWT button via `AddSecurityDefinition`.

---

## Pre-Push Verification Checklist

- [x] No endpoint returns `401` for a permissions failure (`Forbid()` is used everywhere for authorization failures).
- [x] No customer can read, cancel, or view payment details for another customer's order.
- [x] No courier can create or edit a menu (`403 Forbidden`).
- [x] Every endpoint is either explicitly protected (`[Authorize]` / `FallbackPolicy`) or explicitly `[AllowAnonymous]`.
- [x] Every `"Own only"`, `"Own restaurant"`, and `"Assigned only"` cell in the permission matrix is backed by a dedicated `AuthorizationHandler`.
- [x] Swagger displays both `401` and `403` on every affected endpoint.
- [x] `AddisEats.http` includes valid requests and cross-account `403` attempts for every resource-protected endpoint.
