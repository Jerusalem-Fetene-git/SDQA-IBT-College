# Selam Library API

Selam Library API is a RESTful backend built in ASP.NET Core (.NET 8) for managing book lending across Selam Public Library branches in Addis Ababa (Bole, Piassa, Kazanchis). It supports branch and catalogue discovery, JWT authentication with refresh-token rotation, object-level loan authorization, and atomic concurrency control to prevent double-borrowing the last copy of a book. External notifications are decoupled through an interface, feature flag, and bounded background queue so core lending never blocks on mail delivery.

## Running it
**Prerequisites**: .NET 8 SDK (`8.0+`), and optionally Node.js + `newman` (`npm i -g newman newman-reporter-htmlextra`) for the test suite.

Set the development JWT signing key (required at startup by `ValidateOnStart`) and start the API in one command:
```bash
dotnet user-secrets init --project SelamLibrary.Api
dotnet user-secrets set "Jwt:SigningKey" "selam-library-dev-signing-key-minimum-32-bytes!" --project SelamLibrary.Api
dotnet run --project SelamLibrary.Api
```
Or run directly from a clean clone in one command using an environment variable:
```bash
Jwt__SigningKey="selam-library-dev-signing-key-minimum-32-bytes!" dotnet run --project SelamLibrary.Api
```
Swagger UI: `http://localhost:5217/swagger`

**Seeded Demo Accounts**:
- Member 1: `0911223344` / `Library@2026!`
- Member 2: `0911556677` / `Library@2026!`
- Librarian: `0911889900` / `Librarian@2026!`

## Feature flags
| Flag | Default | Effect |
|---|---|---|
| `Features:Notifications` | `false` | `false` binds `FileLoanNotifier` (writes `.eml` to gitignored `outbox/`); `true` binds `SmtpLoanNotifier` |

## Architecture
Single-project layered architecture (`Controllers → Services → Repositories → Domain`), where dependencies point strictly inward:
- `Controllers/`: HTTP routing, model binding, resource authorization checks, `ToResponse()` mapping. Never return entities.
- `Dtos/`: Immutable `record` request allow-lists and flattened response shapes + `Mappings.cs`.
- `Services/`: Business invariants, workflow state machine, and `Result<T>` outcomes.
- `Domain/`: Plain C# entities with UTC timestamps and ID foreign keys (ready for Module 5 EF Core).
- `Repositories/`: Async interfaces (`ILoanRepository`, etc.) backed by singleton `ConcurrentDictionary` stores with an atomic `lock` in `TryBorrowAsync`.
- `Infrastructure/`: `ILoanNotifier` (`FileLoanNotifier` / `SmtpLoanNotifier`), bounded `JobQueue`, `NotificationWorker`, and `StoreHealthCheck`.

## Route table
| Method & Path | Who | Success | Failures |
|---|---|---|---|
| `GET /api/v1/branches` | Anyone | 200 | — |
| `GET /api/v1/books` | Anyone | 200 | — |
| `GET /api/v1/books/{id:int}` | Anyone | 200 | 404 |
| `POST /api/v1/books` | Librarian | 201 | 400, 401, 403, 404, 409 |
| `POST /api/v1/auth/register` | Anyone | 201 | 400, 409 |
| `POST /api/v1/auth/login` | Anyone | 200 | 400, 401, 429 |
| `POST /api/v1/auth/refresh` | Anyone | 200 | 400, 401 |
| `POST /api/v1/auth/logout` | Authenticated | 204 | 401 |
| `POST /api/v1/loans` | Member | 201 | 400, 401, 403, 404, 409, 429 |
| `GET /api/v1/loans/{id:int}` | Owner, Librarian | 200 | 401, 403, 404 |
| `PATCH /api/v1/loans/{id:int}/approve` | Librarian | 200 | 401, 403, 404, 409 |
| `PATCH /api/v1/loans/{id:int}/checkout` | Librarian | 200 | 401, 403, 404, 409 |
| `PATCH /api/v1/loans/{id:int}/return` | Librarian | 200 | 401, 403, 404, 409 |
| `PATCH /api/v1/loans/{id:int}/cancel` | Owner, Librarian | 200 | 401, 403, 404, 409 |
| `GET /api/v1/me/loans` | Authenticated | 200 | 401 |
| `GET /api/v1/health/live` | Anyone | 200 | — |
| `GET /api/v1/health/ready` | Anyone | 200 | 503 |

## Error catalogue
Every non-2xx response returns RFC 9457 `ProblemDetails` with `code` and `traceId` extensions:
- `VALIDATION_FAILED` (400): Malformed DTO or failed DataAnnotations — highlight field errors.
- `ACTIVE_LOAN_LIMIT_REACHED` (400): Member already holds 3 active loans — ask member to return a book.
- `INVALID_CREDENTIALS` (401): Phone or password incorrect — prompt re-entry.
- `INVALID_REFRESH_TOKEN` (401): Refresh token invalid/expired/revoked — redirect to login.
- `NOT_YOUR_LOAN` (403): Caller does not own the loan — do not retry.
- `BOOK_NOT_FOUND` / `LOAN_NOT_FOUND` (404): Id not found — refresh view.
- `NO_COPIES_AVAILABLE` (409): Last copy already loaned — refresh catalogue.
- `ILLEGAL_TRANSITION` / `ALREADY_*` (409): Invalid workflow move — refresh loan state.
- `RATE_LIMITED` (429): IP rate limit hit — wait for `Retry-After`.

## Permission matrix
| Resource / Action | Anonymous | Member (Own) | Member (Other) | Librarian |
|---|---|---|---|---|
| `GET /branches`, `GET /books`, `GET /books/{id}` | Allow | Allow | Allow | Allow |
| `POST /books` | 401 | 403 | 403 | Allow |
| `POST /loans` | 401 | Allow | — | 403 |
| `GET /loans/{id}` | 401 | Allow | 403 | Allow |
| `PATCH /loans/{id}/cancel` | 401 | Allow | 403 | Allow |
| `PATCH /loans/{id}/approve|checkout|return` | 401 | 403 | 403 | Allow |
| `GET /me/loans` | 401 | Allow | — | Allow |

## Notification matrix
| Event | Recipient | Channel (Flag `false`) | Channel (Flag `true`) |
|---|---|---|---|
| Loan requested (`POST /loans`) | Borrowing Member | `.eml` in `outbox/` | SMTP via `SmtpLoanNotifier` |
| Loan cancelled (`PATCH /loans/{id}/cancel`) | Borrowing Member | `.eml` in `outbox/` | SMTP via `SmtpLoanNotifier` |

## Job map
| Job | Trigger | Queue | Worker | Cost of Loss |
|---|---|---|---|---|
| `NotifyJob(LoanId, LoanRequested)` | `LoanService.BorrowAsync` | Bounded `Channel<NotifyJob>` (cap 200) | `NotificationWorker` | Member misses email receipt; loan itself is safely saved |
| `NotifyJob(LoanId, LoanCancelled)` | `LoanService.CancelAsync` | Bounded `Channel<NotifyJob>` (cap 200) | `NotificationWorker` | Member misses cancellation email; copy is still freed |

## Data model
- `User(Id, Phone, FullName, Role, PasswordHash, CreatedUtc)`
- `Branch(Id, Name, Area)`
- `Book(Id, Isbn, Title, Author, Category, BranchId, TotalCopies, CreatedUtc)`
- `Loan(Id, BookId, MemberId, Status, CreatedUtc, DueUtc, ReturnedUtc?, CancelledUtc?)`
- `RefreshToken(Token, UserId, ExpiresUtc, RevokedUtc?, ReplacedBy?)`
- **Invariants**: Max 3 active loans per member; active loans per book <= `TotalCopies`; only owner or librarian may read/cancel a loan.

## Degradation
| Unavailable | Borrowing / Core API | Notifications | What the Customer Sees |
|---|---|---|---|
| Nothing | Works | `FileLoanNotifier` (or SMTP) | Everything works |
| Mail server (SMTP on dead port) | Works | Degrades (`LogWarning`) | `201 Created` returns normally; no email delivered |
| Background worker (unregistered) | Works | Queue fills (drops above 200) | `201 Created` returns normally; no emails processed |
| In-memory store (empty/corrupt) | Down | None | `/health/ready` returns `503 Unhealthy` |

## Logging policy
- Serilog logs one structured line per HTTP request (`Method`, `Path`, `Status`, `Duration`) enriched with `CorrelationId`.
- Framework categories (`Microsoft`, `System`) are set to `Warning`; `SelamLibrary` is set to `Debug`.
- **Never logged**: passwords, `Authorization` headers, JWTs (`Bearer`/`eyJ`), refresh tokens, or full Ethiopian mobile numbers. Only `UserId`, `BookId`, and `LoanId` are logged.

## Testing
Start the API, then run the 12-scenario Newman suite (40+ assertions):
```bash
newman run tests/SelamLibrary.postman_collection.json \
  --environment tests/local.postman_environment.json \
  --reporters cli,htmlextra \
  --reporter-htmlextra-export docs/api-tests.html
```

## Known limitations
1. **In-process concurrency lock**: `InMemoryLoanRepository.TryBorrowAsync` uses a C# `lock`, which prevents double-borrowing on a single instance but would not synchronize across multiple web instances; in Module 5 this moves to a database transaction / constraint in PostgreSQL.
2. **In-memory store**: All data lives in singleton `ConcurrentDictionary` stores, so created loans and registered users reset on application restart; Module 5 replaces only the repository implementations with EF Core + PostgreSQL.
3. **Access token lifetime on logout**: `POST /api/v1/auth/logout` revokes the refresh token, but the stateless JWT access token remains valid for up to 15 minutes until expiration (closing this requires a `jti` denylist in Redis).
```

---