
# Addis Eats API — Day 63 Security Hardening Exercises

This document records all **8 security exercises** from Day 63 (Page 8) against the **Addis Eats** .NET Web API capstone.

---

## Exercise 1 — Six Threat-Model Questions (Written Evidence)

Before modifying any code, all six threat-model questions were evaluated in writing against every endpoint in the API (`Auth`, `Restaurants`, `Orders`, `Health`).  
The full written threat model and OWASP API Top 10 assessment are recorded in [`SECURITY.md`](./SECURITY.md).

---

## Exercise 2 — Mass Assignment / Over-Posting on `POST /api/auth/register`

**Hostile Test:** Sent a registration payload attempting to elevate privileges to a restaurant account:

```json
{
  "phone": "+251911000001",
  "email": "attacker@example.et",
  "fullName": "Hostile User",
  "password": "StrongPassword!1",
  "role": "Restaurant"
}
```

- **Before (if binding directly to `AppUser`):** Model binding would accept `"role": "Restaurant"` and persist a privileged restaurant account controlled by an unverified public caller.
- **Fix:** Bound exclusively to `RegisterRequest(Phone, Email, FullName, Password)` (an allow-list DTO) and hardcoded `Role = "Customer"` and `Verified = false` on the server, hashing the password with `PasswordHasher<AppUser>`.
- **After:** Sending `"role": "Restaurant"` returns `201 Created`, and the returned `UserProfileDto` confirms `"role": "Customer"`. The extra `"role"` field is silently discarded.

---

## Exercise 3 — Manipulating `totalEtb` and `customerId` in `POST /api/orders`

**Hostile Test:** Logged in as **Dawit (`id = 2`)** and sent:

```json
{
  "restaurantId": 1,
  "customerId": 1,
  "totalEtb": 1,
  "isPaid": true,
  "items": [
    { "menuItemId": 1, "quantity": 2 }
  ]
}
```

- **What the API did with `customerId`:** Ignored from the JSON body because `CreateOrderRequest` does not expose `CustomerId`. `OrdersController.PlaceOrder` reads `ClaimTypes.NameIdentifier` from Dawit's JWT, creating the order with `customerId: 2` (never `1`).
- **What the API did with `totalEtb` (and `isPaid`):** Ignored from the JSON body. The server looks up `Doro Wat` (`450 ETB` × `2`) from `Restaurant 1` and sets `totalEtb: 900` and `isPaid: false`.

---

## Exercise 4 — Named CORS Origins from Configuration

Replaced wildcard `AllowAnyOrigin()` with a named policy (`"AddisEatsCors"`) reading `Cors:AllowedOrigins` from configuration:

- `appsettings.Development.json`: `["http://localhost:5173"]`
- `appsettings.json` (Production): `["https://addiseats.et"]` *(zero `localhost` leftovers)*
- Scoped methods: `GET`, `POST`, `PUT`, `PATCH`, `DELETE`
- Scoped headers: `Authorization`, `Content-Type`
- Enabled `.AllowCredentials()` and placed `app.UseCors("AddisEatsCors")` **before** `app.UseAuthentication()` so `OPTIONS` preflight requests receive `204 No Content` with `Access-Control-Allow-Origin: http://localhost:5173` instead of `401 Unauthorized`.
- Confirmed requests from `http://localhost:5173` succeed while requests with `Origin: https://evil.example` receive no `Access-Control-Allow-Origin` header.

---

## Exercise 5 — Security Headers Middleware & `Server` Header Removal

Disabled Kestrel's default header (`o.AddServerHeader = false`) and added security-headers middleware before `await next()`:

```http
X-Content-Type-Options: nosniff
X-Frame-Options: DENY
Referrer-Policy: no-referrer
Content-Security-Policy: default-src 'none'
```

**Verification (`curl -I https://localhost:<port>/api/restaurants` or Browser DevTools -> Network -> Response Headers):**
- All four security headers are present on every response (`200`, `401`, `403`, `429`, `500`).
- Neither `Server: Kestrel` nor `X-Powered-By` appears in the response headers.

---

## Exercise 6 — Payload, Collection, and Page-Size Caps

Applied input size caps across the API:
1. **Kestrel request body limit:** `o.Limits.MaxRequestBodySize = 2 * 1024 * 1024` (2 MB).
2. **DTO collection cap:** `[MinLength(1), MaxLength(50, ErrorMessage = "At most 50 items per order.")]` on `CreateOrderRequest.Items` (and `[Range(1, 50)]` on item `Quantity`).
3. **Pagination clamp:** `limit = Math.Clamp(limit, 1, 100);` and `page = Math.Max(page, 1);` on `GET /api/restaurants` and `GET /api/restaurants/{id}/menu`.

**Recorded Response for 10 MB Request Body (`POST /api/orders`):**
- **Status:** `HTTP/1.1 413 Payload Too Large`
- **Body:** ProblemDetails JSON with `status: 413`, `title: "Request body too large."`, and `traceId` (no stack trace).
- **Recorded Response for `?limit=1000000`:** Clamped silently to `100` items per page; returns `200 OK` with `limit: 100`.
- **Recorded Response for 51 order line items:** `HTTP/1.1 400 Bad Request` validation error `"At most 50 items per order."`.

---

## Exercise 7 — JWT Signing Key Moved to User Secrets

1. Initialized user secrets and set the development signing key:
   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "Jwt:SigningKey" "AddisEats-Dev-Only-32+Byte-Random-Signing-Key-991827"
   ```
2. Removed all signing keys and fallback string literals from `appsettings.json`, `appsettings.Development.json`, and `Program.cs`. `Program.cs` fails fast on startup if `Jwt:SigningKey` is missing.
3. Verified `dotnet run` starts cleanly in Development, issues/validates JWTs using user secrets, and `appsettings.json` contains zero credentials or keys.

---

## Exercise 8 — Rate Limiting with `Retry-After` Header

Configured `AddRateLimiter` in `Program.cs`:
- `"auth"` policy (`login`, `register`, `refresh`): **5 requests / 1 minute**, partitioned by client IP.
- `"orders"` policy (`PlaceOrder`, `Cancel`, `UpdateStatus`): **10 requests / 1 minute**, partitioned by authenticated user subject (`ClaimTypes.NameIdentifier`) so Ethiopian mobile CGNAT users do not share a single bucket.
- `"reads"` policy (`BrowseRestaurants`, `BrowseMenu`): **100 requests / 1 minute**, partitioned by subject or IP.

**Recorded Responses When Exceeded:**
- **6th `POST /api/auth/login` within 60 seconds:**
  - Status: `HTTP/1.1 429 Too Many Requests`
  - Header: `Retry-After: 60` (remaining window seconds)
  - Body: `{ "title": "Too many requests.", "status": 429, "traceId": "..." }`
- **11th `POST /api/orders` within 60 seconds by Almaz:**
  - Status: `HTTP/1.1 429 Too Many Requests`
  - Header: `Retry-After: 60`
  - Verified Dawit (different user subject) can still place orders normally without being locked out by Almaz's burst.