# Addis Eats API — Validation & Error Handling (Day 58)

A .NET 8 Web API implementing the five-layer validation pipeline, `Result<T>` business-rule reporting, and global `ProblemDetails` (RFC 7807) exception handling from **Day 58 — Validation & Error Handling**.

---

## Learning Goals Implemented

1. **Five Validation Layers (each rule lives in exactly one place)**
   - **Layer 1 — Route Constraints (`404`)**: `{id:int}` on `GET /api/v1/orders/{id:int}` and `{restaurantId:int}` on menu item routes reject malformed URLs before model binding.
   - **Layer 2 — Model Binding (`400`)**: Framework JSON/type binding rejects invalid types (e.g. `qty: "two"`).
   - **Layer 3 — Data Annotations & `IValidatableObject` (`400`)**:
     - Built-in attributes with custom error messages (`[Required]`, `[Range]`, `[StringLength]`, `[MinLength]`).
     - Custom `EthiopianMobileAttribute` accepting `09xxxxxxxx`, `07xxxxxxxx`, `+2519xxxxxxxx`, and `+2517xxxxxxxx`.
     - Custom `EtbAmountAttribute` rejecting `<= 0` and values with more than two decimal places (`decimal` only).
     - Cross-field validation via `IValidatableObject` ensuring `ScheduledFor` is provided when `IsScheduled` is `true`.
     - Customized `ApiBehaviorOptions.InvalidModelStateResponseFactory` attaching `"code": "VALIDATION_FAILED"` and `"traceId"`.
   - **Layer 4 — Business Rules via `Result<T>` (`404`, `409`, `422`)**:
     - `IOrderService.Place` returns `Result<Order>` instead of throwing exceptions for expected business outcomes.
     - Returns `RESTAURANT_NOT_FOUND` (`404`), `RESTAURANT_CLOSED` (`409`), and `AMOUNT_INVALID` (`422`).
     - Order totals (`SubtotalEtb`, `DeliveryFeeEtb`, `TotalEtb`) are computed strictly on the server—never accepted from the client.
   - **Layer 5 — Database Constraints**: Last-resort integrity guard (unique/foreign keys in Module 5).

2. **Global Exception Handling Middleware**
   - `ExceptionHandlingMiddleware` is registered **first** in `Program.cs` so it wraps every downstream middleware and controller.
   - Logs each unhandled exception once with `traceId`, HTTP method, and request path.
   - Uses pattern matching to map known infrastructure/domain exceptions (`ArgumentException`, `UnauthorizedAccessException`, `NotFoundException`, `PaymentDeclinedException`, `GatewayUnreachableException`) and falls back to `500 INTERNAL_ERROR` with a generic title.
   - Never leaks stack traces, connection strings, or raw exception messages on `500` responses.

---

## Running the Project

```bash
dotnet restore
dotnet run