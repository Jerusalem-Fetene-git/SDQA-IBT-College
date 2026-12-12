# Completeness Audit (`docs/AUDIT.md`)

| Capability | Exists | Wired | Tested | Notes |
|---|:---:|:---:|:---:|---|
| Project structure, DI (`ValidateOnBuild`, `ValidateScopes`) | Y | Y | Y | Verified at boot |
| Health endpoints (`/health/live`, `/health/ready`) | Y | Y | Y | Newman waits on `/health/live` |
| Paging, filtering & route constraints (`{id:int}`) | Y | Y | Y | `BookQuery` + `Math.Clamp` + route 404 |
| 5-layer validation, `Result<T>`, `ProblemDetails`, `Errors` | Y | Y | Y | `InvalidModelStateResponseFactory` + `ToResponse` |
| Middleware pipeline order, correlation IDs, Serilog, Swagger | Y | Y | Y | `CorrelationId` before `UseSerilogRequestLogging` |
| Register, login, refresh rotation, logout | Y | Y | Y | Covered by Newman scenarios 1 & 11 |
| Roles, resource handlers, `FallbackPolicy`, 401 vs 403 | Y | Y | Y | Cross-account `GET /loans/1` returns 403 |
| HTTPS/HSTS, CORS before Auth, headers, limits, rate limit, secrets | Y | Y | Y | Rate limit tested by scenario 12 (`429`) |
| `ILoanNotifier` interface, fake default, feature flag | Y | Y | Y | `.eml` artifacts written to `outbox/` |
| Bounded `Channel<T>` queue & `NotificationWorker` | Y | Y | Y | Request returns 201 immediately without waiting |
| `JwtOptions` & config `ValidateOnStart` | Y | Y | Y | Fails fast at boot if `SigningKey` missing |
```

---