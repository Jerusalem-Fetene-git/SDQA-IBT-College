# Module 4 · Day 57 — REST API Design (Exercises)

> **Track:** .NET (C#) · Module 4 — Backend Track  
> **Capstone Repository:** `AddisEats.Api` (`net8.0`)  
> **Git Workflow Note:** Push one commit per exercise.

---

## Table of Contents
1. [Exercise 1 — Complete Route Table](#exercise-1--complete-route-table)
2. [Exercise 2 — Path Segment Audit (Identifier vs. Filter)](#exercise-2--path-segment-audit-identifier-vs-filter)
3. [Exercise 3 — Rewriting Verbs in Paths (Three Ways + Choice)](#exercise-3--rewriting-verbs-in-paths-three-ways--choice)
4. [Exercise 4 — Addis Eats Error Catalogue (10 Codes)](#exercise-4--addis-eats-error-catalogue-10-codes)
5. [Exercise 5 — Status Code Judgement](#exercise-5--status-code-judgement)
6. [Exercise 6 — Rewriting 12 Badly Designed Routes](#exercise-6--rewriting-12-badly-designed-routes)
7. [Exercise 7 — REST vs. GraphQL vs. gRPC (Three Scenarios)](#exercise-7--rest-vs-graphql-vs-grpc-three-scenarios)
8. [Exercise 8 — Unknown Query Parameters Policy & Implementation](#exercise-8--unknown-query-parameters-policy--implementation)

---

## Exercise 1 — Complete Route Table

| Method | Path | Purpose | Success Code | Possible Failure Codes |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/restaurants` | List active restaurants (query: `area`, `areas`, `maxFeeEtb`, `sort`, `page`, `limit`, `fields`) | `200 OK` | `400 Bad Request` |
| `GET` | `/api/v1/restaurants/{id}` | Retrieve a single restaurant by ID | `200 OK` | `404 Not Found` |
| `GET` | `/api/v1/restaurants/{id}/menu-items` | List menu items for a restaurant (query: `category`, `page`, `limit`) | `200 OK` | `400 Bad Request`, `404 Not Found` |
| `POST` | `/api/v1/restaurants/{id}/menu-items` | Add a menu item to a restaurant | `201 Created` | `400 Bad Request`, `401 Unauthorized`, `403 Forbidden`, `404 Not Found`, `422 Unprocessable Entity` |
| `PATCH` | `/api/v1/menu-items/{id}` | Update price or availability of a menu item | `200 OK` | `400 Bad Request`, `401 Unauthorized`, `403 Forbidden`, `404 Not Found`, `422 Unprocessable Entity` |
| `GET` | `/api/v1/orders` | List orders for the caller (query: `status`, `page`, `limit`) | `200 OK` | `400 Bad Request`, `401 Unauthorized` |
| `GET` | `/api/v1/orders/{id}` | Retrieve a single order by ID | `200 OK` | `401 Unauthorized`, `403 Forbidden`, `404 Not Found` |
| `POST` | `/api/v1/orders` | Place a new food order | `201 Created` | `400 Bad Request`, `401 Unauthorized`, `404 Not Found`, `409 Conflict`, `422 Unprocessable Entity` |
| `PATCH` | `/api/v1/orders/{id}/status` | Transition an order's lifecycle status | `200 OK` | `400 Bad Request`, `401 Unauthorized`, `403 Forbidden`, `404 Not Found`, `409 Conflict` |
| `DELETE` | `/api/v1/orders/{id}` | Cancel an existing order | `204 No Content` | `401 Unauthorized`, `403 Forbidden`, `404 Not Found`, `409 Conflict` |
| `POST` | `/api/v1/payments/telebirr` | Initiate an ETB payment via TeleBirr | `201 Created` | `400 Bad Request`, `401 Unauthorized`, `402 Payment Required`, `404 Not Found`, `422 Unprocessable Entity`, `503 Service Unavailable` |
| `POST` | `/api/v1/auth/login` | Authenticate credentials and issue a JWT | `200 OK` | `400 Bad Request`, `401 Unauthorized` |

---

## Exercise 2 — Path Segment Audit (Identifier vs. Filter)

### Segment Classification Audit
| Route | Segment-by-Segment Classification | Status |
| :--- | :--- | :--- |
| `/api/v1/restaurants` | `api` (prefix) / `v1` (version) / `restaurants` (collection noun) | Clean |
| `/api/v1/restaurants/{id}` | `restaurants` (collection noun) / `{id}` (**identifier**) | Clean |
| `/api/v1/restaurants/{id}/menu-items` | `restaurants` (collection noun) / `{id}` (**identifier**) / `menu-items` (child collection noun) | Clean |
| `/api/v1/menu-items/{id}` | `menu-items` (collection noun) / `{id}` (**identifier**) | Clean |
| `/api/v1/orders/{id}/status` | `orders` (collection noun) / `{id}` (**identifier**) / `status` (sub-resource noun) | Clean |
| `/api/v1/payments/telebirr` | `payments` (collection noun) / `telebirr` (provider sub-resource noun) | Clean |
| `/api/v1/auth/login` | `auth` (domain noun) / `login` (intentional action path — see Exercise 3) | Documented |

### What Was Moved & Changed
1. **Removed Day 56's temporary `GET /api/v1/restaurants/by-name/{name}`:** `{name}` acted as a **filter** rather than a primary identifier, so it was removed from the path and replaced with query filtering (`GET /api/v1/restaurants?name=...`).
2. **Renamed `/api/v1/restaurants/{id}/menu` → `/api/v1/restaurants/{id}/menu-items`:** Made the child collection plural and hyphenated (`menu-items`) to stay consistent with plural collection naming across every endpoint.
3. **Confirmed all filtering, sorting, and pagination stay in the query string:** `area`, `areas`, `maxFeeEtb`, `category`, `status`, `sort`, `page`, `limit`, and `fields` live exclusively after `?`.

---

## Exercise 3 — Rewriting Verbs in Paths (Three Ways + Choice)

### 1. Authentication (`login`)
* **`PATCH /api/v1/auth/session`** *(sub-resource state)* — Update an active session state.
* **`POST /api/v1/auth/sessions`** *(event/resource creation)* — Create a new login session or token resource.
* **`POST /api/v1/auth/login`** *(named verb scoped to resource)* — Explicit authentication action.
* **Choice & Reason:** **`POST /api/v1/auth/login`** — Login is an authentication operation rather than a stored CRUD resource, so an explicit scoped verb is the clearest and most conventional choice.

### 2. Order Cancellation (`cancel`, if modelled outside `DELETE`)
* **`PATCH /api/v1/orders/{id}/status`** `{ "status": "Cancelled" }` *(sub-resource state)*
* **`POST /api/v1/orders/{id}/cancellations`** `{ "reason": "..." }` *(event as a resource)*
* **`POST /api/v1/orders/{id}/cancel`** *(named verb scoped to resource)*
* **Choice & Reason:** **`PATCH /api/v1/orders/{id}/status`** — Cancelling is a lifecycle state transition on an existing order, so updating the `status` sub-resource avoids putting a verb in the URL.

### 3. TeleBirr Payment Initiation (avoiding `/charge` or `/pay`)
* **`PATCH /api/v1/orders/{id}/payment`** *(sub-resource state)*
* **`POST /api/v1/payments/telebirr`** *(resource creation)*
* **`POST /api/v1/orders/{id}/pay`** *(named verb scoped to resource)*
* **Choice & Reason:** **`POST /api/v1/payments/telebirr`** — Modelling the payment attempt as creating a payment resource keeps the path verb-free while supporting `201 Created` and a `Location` header.

---

## Exercise 4 — Addis Eats Error Catalogue (10 Codes)

All errors use the RFC 7807 `ProblemDetails` shape with a machine-readable `code` in extensions (or `type`) and a customer-friendly `detail` message.

| Code | Status | When | Customer-Facing Message |
| :--- | :--- | :--- | :--- |
| `VALIDATION_FAILED` | `400` | Request body or query string is missing or malformed | `"Some of the details you entered are invalid. Please check and try again."` |
| `UNAUTHORIZED` | `401` | Missing, expired, or invalid JWT token | `"Your session has expired. Please log in again to continue."` |
| `PAYMENT_DECLINED` | `402` | TeleBirr refused or failed to authorise the charge | `"Your TeleBirr payment could not be completed. Please check your balance and try again."` |
| `FORBIDDEN` | `403` | Authenticated caller lacks permission for the action | `"You do not have permission to perform this action."` |
| `RESTAURANT_NOT_FOUND` | `404` | The requested restaurant ID does not exist | `"We could not find that restaurant."` |
| `ORDER_NOT_FOUND` | `404` | The requested order ID does not exist | `"We could not find that order."` |
| `RESTAURANT_CLOSED` | `409` | Placing an order outside the restaurant's opening hours | `"This restaurant is currently closed and not accepting orders."` |
| `ORDER_ALREADY_DELIVERED` | `409` | Attempting to cancel or modify a delivered order | `"This order has already been delivered and can no longer be cancelled."` |
| `AMOUNT_INVALID` | `422` | Well-formed JSON containing a zero or negative ETB total | `"Order amounts must be greater than zero ETB."` |
| `PAYMENT_PROVIDER_UNAVAILABLE` | `503` | Downstream TeleBirr gateway is unreachable or timed out | `"TeleBirr is temporarily unavailable. Please try again in a few minutes."` |

---

## Exercise 5 — Status Code Judgement

- **A search returning no rows:** **`200 OK`** — The search request succeeded and truthfully found zero matching items (`data: []`), whereas `404` would falsely claim the endpoint does not exist.
- **Cancelling an order already delivered:** **`409 Conflict`** — The request itself is valid, but cancelling conflicts with the order's current `Delivered` state.
- **A request with a negative ETB total:** **`422 Unprocessable Entity`** — The JSON body parsed cleanly, but the negative ETB amount violates a domain business rule.
- **A valid token belonging to a courier attempting to edit a menu:** **`403 Forbidden`** — The server knows who the caller is (valid credentials), but their courier role is not permitted to edit menus.

---

## Exercise 6 — Rewriting 12 Badly Designed Routes

*(Note: The specific in-class handout is not included in the attached PDF. Below is a representative 12-route badly designed Addis Eats API covering every naming, method, nesting, and versioning rule from Parts 2–4 so you can apply the exact same mapping to your handout.)*

| # | Original Bad Route | Rule Broken | Rewritten REST Route |
| :--- | :--- | :--- | :--- |
| 1 | `GET /api/v1/getAllRestaurants` | Verb in path (`getAll`) + camelCase | `GET /api/v1/restaurants` |
| 2 | `GET /api/v1/restaurant/14` | Singular collection noun (`restaurant`) | `GET /api/v1/restaurants/14` |
| 3 | `GET /api/v1/restaurants?id=14` | Identifier placed in query string instead of path | `GET /api/v1/restaurants/14` |
| 4 | `GET /api/v1/restaurants/area/Bole` | Filter placed in path instead of query string | `GET /api/v1/restaurants?area=Bole` |
| 5 | `GET /api/v1/restaurants/14/Menu_Items/` | Uppercase/underscore + trailing slash | `GET /api/v1/restaurants/14/menu-items` |
| 6 | `POST /api/v1/createOrder` | Verb in path (`create`) + camelCase | `POST /api/v1/orders` |
| 7 | `GET /api/v1/orders/91.json` | File extension in URL (`.json`) | `GET /api/v1/orders/91` |
| 8 | `POST /api/v1/updateOrderStatus?id=91` | Verb in path + wrong method (`POST` vs. `PATCH`) + ID in query | `PATCH /api/v1/orders/91/status` |
| 9 | `GET /api/v1/deleteOrder/91` | Unsafe `GET` mutating state + verb in path | `DELETE /api/v1/orders/91` |
| 10 | `GET /api/v1/restaurants/14/menu-items/7/reviews/3` | Over-nested path (3 levels deep) | `GET /api/v1/reviews/3` *(or `GET /api/v1/reviews?menuItemId=7`)* |
| 11 | `POST /api/orders/payWithTelebirr` | Missing `/api/v1` version + verb + camelCase | `POST /api/v1/payments/telebirr` |
| 12 | `GET /api/v1/restaurants/list?limit=100000` | Verb in path (`list`) + uncapped `limit` | `GET /api/v1/restaurants?page=1&limit=20` *(with max cap enforced)* |

---

## Exercise 7 — REST vs. GraphQL vs. gRPC (Three Scenarios)

1. **A public mobile API → REST**  
   REST uses standard HTTP verbs, status codes, and URL-based caching that every mobile network, proxy, and developer can work with without requiring generated binary clients. Its uniform interface and explicit versioning (`/api/v1`) also let public mobile apps and the backend evolve independently without breaking older app versions already installed on users' phones.

2. **An internal service-to-service call → gRPC**  
   Because you control both services internally, gRPC's contract-first `.proto` schemas and auto-generated clients prevent serialization mismatches at compile time. Its compact binary Protobuf payloads over HTTP/2 also deliver lower latency and higher throughput than JSON, while avoiding the browser limitations that make gRPC a poor fit for public APIs.

3. **A dashboard needing six resources on one screen → GraphQL**  
   Fetching six distinct resources with REST would require six separate round trips and often over-fetch dozens of fields the dashboard never displays. GraphQL lets the dashboard ask for the exact fields it needs across all six resources in a single query and a single HTTP request.

---

## Exercise 8 — Unknown Query Parameters Policy & Implementation

### Policy Decision: **Reject Unknown Query Parameters (`400 Bad Request`)**
- **Choice:** `AddisEats.Api` **rejects** unknown query parameters with `400 Bad Request` using the standard RFC 7807 `ValidationProblemDetails` shape, and caps `limit` at `100`.
- **Why:** Rejecting unknown keys immediately catches client typos (such as `?areaa=Bole` or `?maxFee=50`) instead of silently returning unfiltered data that looks valid.

### Implementation (`Filters/AllowedQueryParamsAttribute.cs`)
```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AddisEats.Api.Filters;

[AttributeUsage(AttributeTargets.Method)]
public class AllowedQueryParamsAttribute : ActionFilterAttribute
{
    private readonly HashSet<string> _allowed;

    public AllowedQueryParamsAttribute(params string[] allowed)
    {
        _allowed = new HashSet<string>(allowed, StringComparer.OrdinalIgnoreCase);
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var unknownKeys = context.HttpContext.Request.Query.Keys
            .Where(k => !_allowed.Contains(k))
            .ToList();

        if (unknownKeys.Count > 0)
        {
            foreach (var key in unknownKeys)
            {
                context.ModelState.AddModelError(key, $"Unknown query parameter '{key}'.");
            }

            context.Result = new BadRequestObjectResult(new ValidationProblemDetails(context.ModelState)
            {
                Type = "https://addiseats.et/errors/validation",
                Title = "One or more validation errors occurred.",
                Status = StatusCodes.Status400BadRequest,
                Detail = "One or more query parameters are not supported on this endpoint."
            });
        }
    }
}
```

### Applying to `Controllers/RestaurantsController.cs`
```csharp
[HttpGet]
[AllowedQueryParams("area", "areas", "maxFeeEtb", "sort", "page", "limit", "fields")]
public IActionResult GetAll([FromQuery] RestaurantQuery query)
{
    if (query.Limit is < 1 or > 100)
    {
        ModelState.AddModelError(nameof(query.Limit), "Limit must be between 1 and 100.");
        return ValidationProblem(ModelState);
    }

    var results = _service.Search(query)
        .Select(r => r.ToDto())
        .ToList();

    return Ok(new { data = results, page = query.Page, pageSize = query.Limit });
}

[HttpGet("{id:int}/menu-items")]
[AllowedQueryParams("category", "page", "limit")]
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

### Sample `400 Bad Request` Response (`GET /api/v1/restaurants?areaa=Bole`)
```json
{
  "type": "https://addiseats.et/errors/validation",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "detail": "One or more query parameters are not supported on this endpoint.",
  "errors": {
    "areaa": [
      "Unknown query parameter 'areaa'."
    ]
  }
}
```