# Security Audit & Threat Model — Addis Eats API

## 1. Six Threat-Model Questions (Pre-Change Audit & Final State)

| # | Question | Target / Check | Initial Finding & Final Status |
|---| :--- | :--- | :--- |
| **1** | **What can I reach without a token?** | `GET /health`, `POST /api/auth/register`, `POST /api/auth/login`, `POST /api/auth/refresh`, `GET /api/restaurants`, `GET /api/restaurants/{id}/menu` | **Already fine (verified):** All six are intentionally public (`[AllowAnonymous]`). `FallbackPolicy` requires an authenticated user on everything else, so any unannotated endpoint fails closed with `401 Unauthorized`. |
| **2** | **What can I reach with the wrong token?** | Courier token against Restaurant & Customer endpoints (`POST /menu-items`, `PUT /menu-items/{id}`, `POST /orders`, `POST /orders/{id}/cancel`, `GET /orders/{id}/payment`) | **Already fine (verified):** Every endpoint returns `403 Forbidden` (`Forbid()`, never `401`) when called with a valid token holding the wrong role or lacking the `VerifiedRestaurant` claim. |
| **3** | **What if I change the id?** | `GET /api/orders/91` -> `92`, `POST /api/orders/91/cancel`, `PATCH /api/orders/91/status`, `GET /api/orders/91/payment`, `POST/PUT /api/restaurants/{id}/menu-items` | **Already fine (verified):** Resource handlers (`OrderOwnerHandler`, `OrderRestaurantHandler`, `OrderCourierHandler`, `RestaurantOwnerHandler`) enforce object-level ownership and return `403 Forbidden` for cross-account IDs. |
| **4** | **What if I send extra fields?** | `"role": "Restaurant"` on register; `"totalEtb": 1`, `"customerId": 1`, `"isPaid": true` on place order | **Hardened:** All endpoints bind strictly to explicit request DTOs (`RegisterRequest`, `CreateOrderRequest`). Identity (`CustomerId`), money (`TotalEtb`), payment state (`IsPaid`), and permissions (`Role`, `Verified`) are assigned or computed solely on the server. |
| **5** | **What if I send far too much?** | `?limit=1000000`, 51+ order items, 10 MB request body, burst requests to `/login` and `/orders` | **Hardened:** Added Kestrel `MaxRequestBodySize = 2 MB`, `[MaxLength(50)]` on order collections, `Math.Clamp(limit, 1, 100)` on paging, and partitioned fixed-window rate limiting (`auth`: 5/min, `orders`: 10/min, `reads`: 100/min) with `Retry-After`. |
| **6** | **What does the error tell me?** | Unhandled 500s, `401` login failures, response headers, logs, repository | **Hardened:** Global `UseExceptionHandler` strips exception messages and stack traces and returns only a `traceId`. Login returns generic `"Invalid credentials."` (no user enumeration). `Server` header is disabled. Signing keys removed from `appsettings.json` and moved to `user-secrets` / env vars. |

---

## 2. OWASP API Security Top 10 (2023) — One-Sentence Assessment

1. **API1:2023 Broken Object Level Authorization:** Not exposed because dedicated `IAuthorizationHandler` implementations verify ownership on every order and restaurant/menu mutation.
2. **API2:2023 Broken Authentication:** Not exposed because passwords use `PasswordHasher<AppUser>`, login prevents user enumeration, JWTs expire in 15 minutes, and refresh tokens rotate on each use.
3. **API3:2023 Broken Object Property Level Authorization:** Not exposed because explicit input and output DTOs prevent mass assignment of `Role`/`TotalEtb`/`IsPaid` and hide internal fields such as `PasswordHash`, `OwnerPhone`, and `CommissionRate`.
4. **API4:2023 Unrestricted Resource Consumption:** Mitigated by capping request bodies at 2 MB, limiting order collections to 50 items, clamping page sizes to 100, and enforcing partitioned rate limits with `Retry-After`.
5. **API5:2023 Broken Function Level Authorization:** Not exposed because `FallbackPolicy` defaults all routes to authenticated, `[Authorize]` is applied at the controller level, and role/policy attributes restrict administrative actions.
6. **API6:2023 Unrestricted Access to Sensitive Business Flows:** Mitigated on order placement and authentication through per-user and per-IP rate limiters (`orders`: 10/min, `auth`: 5/min).
7. **API7:2023 Server Side Request Forgery:** Not exposed because no endpoint accepts or fetches client-supplied URLs.
8. **API8:2023 Security Misconfiguration:** Mitigated by enforcing HTTPS redirection, production HSTS, named configuration-driven CORS origins, the four security headers, `Server` header removal, and development-only Swagger.
9. **API9:2023 Improper Inventory Management:** Not exposed because only the current `/api/*` endpoints exist, with no deprecated unpatched `v1` routes left active.
10. **API10:2023 Unsafe Consumption of Third-Party APIs:** Not currently exposed (no outbound third-party payment/partner API calls yet; when added, responses and webhooks must be verified server-side).

---

## 3. Security Checklist Verification

- **Identity:** `PasswordHasher<AppUser>` used; generic `401` on login (`"Invalid credentials."`); 15-minute JWTs; rotating single-use refresh tokens.
- **Permission:** Every endpoint explicitly protected or `[AllowAnonymous]`; `FallbackPolicy` active; resource handlers on every owned entity.
- **Input:** Zero identity, money, or permission fields bound from request bodies; `MaxRequestBodySize = 2 MB`; `[MaxLength(50)]` on collections; `Math.Clamp(limit, 1, 100)` on paging.
- **Transport:** `UseHttpsRedirection()`, production-only `UseHsts()`, named `Cors:AllowedOrigins` read from configuration, `UseCors()` before `UseAuthentication()`, four security headers set, `Server` header suppressed.
- **Abuse:** Rate limits on `auth` (5/min), `orders` (10/min, partitioned by user subject), and `reads` (100/min); `429` includes `Retry-After`.
- **Secrets:** Zero secrets in `appsettings.json` or Git history; `dotnet user-secrets` in development; `Jwt__SigningKey` environment variable in production.
- **Disclosure:** Global exception handler returns `traceId` without stack traces or internal names; no tokens or PII written to logs.