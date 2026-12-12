# Selam Library API — Design Document

## 1. The Domain
A Member searches Books across Selam Public Library Branches in Addis Ababa (Bole, Piassa, Kazanchis).
A Book belongs to one Branch and holds a fixed number of physical TotalCopies.
A Member requests a Loan for a Book, holding at most three active Loans at a time.
A Librarian approves pickup, checks out the physical copy, and records its return.
Active Loans for a Book can never exceed its TotalCopies.
Each Loan transition is validated and tracked in UTC.

## 2. The Workflow
```text
Requested -> Approved -> CheckedOut -> Returned
    \           \            \-> Overdue -> Returned
     \-----------\-> Cancelled (before CheckedOut only)
```

## 3. The Hard Thing
Two members request the last available copy of a book (e.g., *Oromay* at Piassa, `TotalCopies = 1`) at the exact same moment.
Without synchronization, both pass the availability check and over-loan the copy.
`InMemoryLoanRepository.TryBorrowAsync` guards the check-and-insert with an in-process `lock`; exactly one caller receives `201 Created` and the second receives `409 NO_COPIES_AVAILABLE`.

## 4. Scope
- **Must have**: Register, login, refresh rotation, logout, browse branches/books, borrow a book with race protection, approve/checkout/return/cancel transitions, resource-based loan access.
- **Should have**: Paging and filtering on `/books` (by area, category, search text, availability) and `/me/loans`, async email `.eml` outbox notifications.
- **Could have**: Automatic overdue scheduler job, member waiting list / hold queue.
- **Will not have**: Fines and TeleBirr billing (separate bounded financial domain), multi-branch inter-library transfers, librarian self-registration (staff accounts are seeded).

## 5. The Route Table
| Method & Path | Who | Success | Failures |
|---|---|---|---|
| `GET /api/v1/branches` | Anyone | 200 | — |
| `GET /api/v1/books` | Anyone | 200 | — |
| `GET /api/v1/books/{id:int}` | Anyone | 200 | 404 |
| `POST /api/v1/books` | Librarian | 201 | 400, 401, 403, 404, 409 |
| `POST /api/v1/auth/register` | Anyone | 201 | 400, 409 |
| `POST /api/v1/auth/login` | Anyone | 200 | 400, 401, 429 |
| `POST /api/v1/auth/refresh` | Anyone | 200 | 400, 401 |
| `POST /api/v1/auth/logout` | Any authenticated | 204 | 401 |
| `POST /api/v1/loans` | Member | 201 | 400, 401, 403, 404, 409, 429 |
| `GET /api/v1/loans/{id:int}` | Owner, Librarian | 200 | 401, 403, 404 |
| `PATCH /api/v1/loans/{id:int}/approve` | Librarian | 200 | 401, 403, 404, 409 |
| `PATCH /api/v1/loans/{id:int}/checkout` | Librarian | 200 | 401, 403, 404, 409 |
| `PATCH /api/v1/loans/{id:int}/return` | Librarian | 200 | 401, 403, 404, 409 |
| `PATCH /api/v1/loans/{id:int}/cancel` | Owner, Librarian | 200 | 401, 403, 404, 409 |
| `GET /api/v1/me/loans` | Any authenticated | 200 | 401 |
| `GET /api/v1/health/live` | Anyone | 200 | — |
| `GET /api/v1/health/ready` | Anyone | 200 | 503 |

## 6. The Error Catalogue
| Code | Status | Means | Client Should |
|---|---|---|---|
| `VALIDATION_FAILED` | 400 | Request body or query invalid | Highlight named fields |
| `ACTIVE_LOAN_LIMIT_REACHED` | 400 | Member already has 3 active loans | Instruct member to return a book first |
| `INVALID_CREDENTIALS` | 401 | Wrong phone or password | Prompt re-entry |
| `INVALID_REFRESH_TOKEN` | 401 | Refresh token missing, expired, or revoked | Redirect to login |
| `NOT_YOUR_LOAN` | 403 | Caller does not own this loan | Do not retry; show access denied |
| `BOOK_NOT_FOUND` / `LOAN_NOT_FOUND` | 404 | Resource id does not exist | Refresh list |
| `NO_COPIES_AVAILABLE` | 409 | Last copy taken or out of stock | Refresh book availability |
| `ILLEGAL_TRANSITION` / `ALREADY_*` | 409 | State transition invalid for current status | Refresh loan state |
| `RATE_LIMITED` | 429 | Rate limit exceeded | Wait for `Retry-After` seconds |

## 7. The Permission Matrix
| Action | Anonymous | Member (Own) | Member (Other) | Librarian |
|---|---|---|---|---|
| List branches / Search books | Allow | Allow | Allow | Allow |
| Add book (`POST /books`) | 401 | 403 | 403 | Allow |
| Borrow book (`POST /loans`) | 401 | Allow | — | 403 |
| Read loan (`GET /loans/{id}`) | 401 | Allow | 403 | Allow |
| Cancel loan (`PATCH /loans/{id}/cancel`) | 401 | Allow | 403 | Allow |
| Approve / Checkout / Return loan | 401 | 403 | 403 | Allow |
| List own loans (`GET /me/loans`) | 401 | Allow | — | Allow |

## 8. The Data Model
```text
User         Id, Phone (unique), FullName, Role, PasswordHash, CreatedUtc
Branch       Id, Name, Area
Book         Id, Isbn, Title, Author, Category, BranchId -> Branch, TotalCopies, CreatedUtc
Loan         Id, BookId -> Book, MemberId -> User, Status, CreatedUtc, DueUtc, ReturnedUtc?, CancelledUtc?
RefreshToken Token, UserId -> User, ExpiresUtc, RevokedUtc?, ReplacedBy?
```
**Invariants**:
1. A member may hold at most 3 active loans (`Status` not in `{Returned, Cancelled}`).
2. Active loans for a book must never exceed `Book.TotalCopies`.
3. Only the owning member or a librarian may read or cancel a loan.

## 9. The Build Plan & Risk Register
- **Day 72**: Entities, singleton stores, DTOs, unauthenticated endpoints, validation, `Result<T>`.
- **Day 73**: Identity (`register`/`login`/`refresh`/`logout`), `[Authorize]` + `FallbackPolicy`, resource handlers, 6-area security pass.
- **Day 74**: Concurrency race demo, `ILoanNotifier` + queue worker, Swagger/OpenAPI export, Newman suite, clean-clone test.

| Risk | Signal | Mitigation |
|---|---|---|
| Scope too large | Day 72 ends with core CRUD unfinished | Drop `Could have` items immediately |
| Hard thing blocks progress | Day 74 90-minute timer expires | Ship in-memory `lock` and document Module 5 constraint |
| SMTP unavailable | Delivery stalls or throws | Default to `FileLoanNotifier` via `Features:Notifications=false` |
| Security skipped | Unprotected controller by Day 74 | Stop feature work and apply `[Authorize]` + `FallbackPolicy` |
```

---