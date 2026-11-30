---

## Day 59 — Middleware Pipeline & Action Filters

### Middleware Pipeline Order (`Program.cs`)

Requests flow down the pipeline in registration order on the way **in**, and unwind in **reverse order** on the way **out**:

1. `ExceptionHandlingMiddleware` — Outermost; catches unhandled exceptions from all downstream components.
2. `CorrelationIdMiddleware` — Reads `X-Correlation-Id` (or generates a GUID), sets `HttpContext.TraceIdentifier`, echoes the header on the response, and opens an `ILogger` scope (`CorrelationId`).
3. `RequestTimingMiddleware` — Wraps downstream execution with `Stopwatch`, logging `Information` normally and `Warning` when elapsed time exceeds `1000ms`.
4. `UseStatusCodePages` / `UseHttpsRedirection` / `UseCors` (Day 55) — Protocol & preflight handling.
5. `UseRouting` — Matches the endpoint without executing it.
6. `UseRateLimiter` (Day 63) — Placed after routing so limits can vary per endpoint.
7. `UseAuthentication` (Day 61) — Populates `HttpContext.User` from the caller's credentials.
8. `UseAuthorization` (Day 62) — Enforces access policies against `HttpContext.User`.
9. `app.Map("/admin", ...)` — Isolated branch where `ApiKeyMiddleware` short-circuits with `401` if `X-Api-Key` is missing.
10. `MapControllers` — Terminal middleware executing MVC actions and filters.

---

### Sample Expected Log Output (Correct Order)

When `POST /api/v1/orders` is called with `X-Correlation-Id: req-bole-2026-001`:

```text
info: AddisEats.Api.Filters.AuditActionFilter[0]
      => CorrelationId: req-bole-2026-001
      Audit executing AddisEats.Api.Controllers.OrdersController.Create (AddisEats.Api) with args [req={"RestaurantId":14,"Area":"Bole","Phone":"0911234567","Items":[{"MenuItemId":7,"Qty":2}],"IsScheduled":false,"ScheduledFor":null}]
info: AddisEats.Api.Filters.AuditActionFilter[0]
      => CorrelationId: req-bole-2026-001
      Audit executed AddisEats.Api.Controllers.OrdersController.Create (AddisEats.Api) -> 201
info: AddisEats.Api.Middleware.RequestTimingMiddleware[0]
      => CorrelationId: req-bole-2026-001
      POST /api/v1/orders -> 201 in 14ms