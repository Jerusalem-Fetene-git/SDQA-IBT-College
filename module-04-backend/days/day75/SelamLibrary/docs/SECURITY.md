# Security Architecture & Pass

## Identity
- Passwords are hashed using ASP.NET Core `IPasswordHasher<User>` (PBKDF2 with per-user salt). No plaintext `Password` property exists on `User`.
- Access tokens are HMAC-SHA256 JWTs (`Jwt:SigningKey` >= 32 chars) valid for 15 minutes in UTC (`DateTime.UtcNow`).
- Refresh tokens are 32-byte CSPRNG opaque strings rotated on every `/auth/refresh` call (`RevokedUtc` and `ReplacedBy` recorded). `/auth/logout` revokes the refresh token row.

## Permission
- Global `FallbackPolicy` requires an authenticated user on every endpoint by default.
- Controllers carry `[Authorize]`; public endpoints (`branches`, `books` GET, `auth/register|login|refresh`, `health/*`) carry explicit `[AllowAnonymous]`.
- Object-level authorization (`GET /loans/{id}`, `PATCH /loans/{id}/cancel`) loads the `Loan` and runs `IAuthorizationService` against `MemberOwnsLoanHandler` and `LibrarianLoanHandler`, returning `403 NOT_YOUR_LOAN` on denial.
- `404` is returned before `403` when a loan id does not exist (trade-off documented in `README.md`).

## Input
- `RegisterRequest` and `CreateLoanRequest` are strict allow-lists: `Role`, `MemberId`, `Status`, and timestamps are never bound from client input.
- Kestrel `MaxRequestBodySize` is capped at 64 KB.
- All strings have `[MaxLength]`, Ethiopian mobile numbers are validated via `^09\d{8}$`, and all page limits are clamped to `[1, 100]` (`Math.Clamp`).

## Transport
- `UseHttpsRedirection()` is active; `UseHsts()` runs outside Development.
- Named CORS origins are loaded from `Cors:AllowedOrigins` and executed before `UseAuthentication()`.
- `SecurityHeadersMiddleware` strips `Server` and sets `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: no-referrer`, and `X-Permitted-Cross-Domain-Policies: none`.

## Abuse
- `POST /api/v1/auth/login` is rate-limited per IP (default 5 requests / 5s window).
- Write endpoints (`POST /books`, `POST /loans`) are rate-limited per IP (20 requests / 60s window).
- Rejections return `429 RATE_LIMITED` with a `Retry-After` header.

## Secrets
- `Jwt:SigningKey` is stored as `""` in `appsettings.json` and provided via `dotnet user-secrets` or environment variable (`Jwt__SigningKey`).
- `outbox/` is listed in `.gitignore`. No secrets exist in working tree or git history.

## Threat Model (Day 63 Questions)
1. *Can a user register as Librarian?* No — `RegisterRequest` has no `Role` field; `AuthService` hardcodes `"Member"`.
2. *Can Member A read Member B's loan?* No — `MemberOwnsLoanHandler` compares `ClaimTypes.NameIdentifier` to `loan.MemberId`, returning `403`.
3. *Can a client pass `MemberId` or `DueUtc` when borrowing?* No — `CreateLoanRequest` accepts only `BookId`; `MemberId` comes from the JWT claim.
4. *Can a brute-force attack hammer `/login`?* Mitigated by fixed-window IP rate limiting returning `429`.
5. *Do logs leak tokens or PII?* No — logs record only `UserId`, `LoanId`, `BookId`, and `CorrelationId`; no phone numbers, passwords, or JWTs are logged.
6. *What happens if CORS runs after Auth?* Prevented — `UseCors()` is explicitly placed before `UseAuthentication()` so `OPTIONS` preflight passes.

## Known Limitations
- The JWT signing key is symmetric and configured for single-service verification; asymmetric keys (RS256) would be used if multiple services verify tokens.
- `/auth/logout` revokes the refresh token but cannot invalidate an already-issued access token, which remains valid for up to 15 minutes until expiry.
- Rate limiting is partitioned by client IP address, which can throttle multiple users behind a shared NAT gateway.
```

---