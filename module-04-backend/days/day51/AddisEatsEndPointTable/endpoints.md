# Addis Eats API — Endpoint Design Document (`endpoints.md`)

**Base Path:** `/api/v1`  
**Format:** JSON (`Content-Type: application/json`)

## Contract Conventions
- **Versioning:** All endpoints are prefixed with `/api/v1`.
- **Collections:** Plural nouns with pagination and filters in the query string; responses follow `{ "data": [...], "page": 1, "pageSize": 20, "total": 47 }`.
- **Errors:** Never return `200` or HTML on failure; responses follow `{ "error": { "code": "...", "message": "...", "details": [...] } }`.
- **Creations:** `POST` requests that create a resource return `201 Created` with a `Location` header pointing to the new resource.

---

## Endpoint Table

| Method | Path | Purpose | Success Code | Likely Failure Code |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/restaurants?area=&page=` | List restaurants with optional area filter and pagination | `200 OK` | `400 Bad Request` (invalid query parameter) |
| `GET` | `/api/v1/restaurants/{id}` | Retrieve details for a single restaurant | `200 OK` | `404 Not Found` (restaurant does not exist) |
| `GET` | `/api/v1/restaurants/{id}/menu?category=` | Retrieve a restaurant's menu, optionally filtered by category | `200 OK` | `404 Not Found` (restaurant does not exist) |
| `POST` | `/api/v1/restaurants/{id}/menu-items` | Add a new item to a restaurant's menu | `201 Created` | `403 Forbidden` (caller lacks menu edit permission) |
| `PATCH` | `/api/v1/menu-items/{id}` | Update part of an existing menu item (e.g., price or availability) | `200 OK` | `422 Unprocessable` (e.g., negative ETB amount) |
| `DELETE` | `/api/v1/menu-items/{id}` | Remove an item from a restaurant's menu | `204 No Content` | `404 Not Found` (menu item does not exist) |
| `GET` | `/api/v1/orders?status=&page=` | List orders with optional status filter and pagination | `200 OK` | `401 Unauthorized` (missing or expired token) |
| `GET` | `/api/v1/orders/{id}` | Retrieve details for a specific order | `200 OK` | `404 Not Found` (order does not exist) |
| `POST` | `/api/v1/orders` | Place a new food order | `201 Created` | `400 Bad Request` (malformed body, e.g., `qty` is `"two"`) |
| `PATCH` | `/api/v1/orders/{id}/status` | Update the status of an existing order | `200 OK` | `409 Conflict` (invalid order state transition) |
| `DELETE` | `/api/v1/orders/{id}` | Cancel an existing order | `204 No Content` | `409 Conflict` (cannot cancel an already delivered order) |
| `POST` | `/api/v1/payments/telebirr` | Initiate an ETB payment via TeleBirr for an order | `201 Created` | `503 Service Unavailable` (TeleBirr is unreachable) |
| `GET` | `/api/v1/payments/{id}` | Retrieve the status and details of a payment transaction | `200 OK` | `404 Not Found` (payment does not exist) |
| `POST` | `/api/v1/users` | Register a new user account | `201 Created` | `409 Conflict` (email or phone already registered) |
| `POST` | `/api/v1/auth/login` | Authenticate user credentials and obtain an access token | `200 OK` | `401 Unauthorized` (invalid credentials) |
| `GET` | `/api/v1/users/me` | Retrieve the currently authenticated user's profile | `200 OK` | `401 Unauthorized` (expired or invalid token) |