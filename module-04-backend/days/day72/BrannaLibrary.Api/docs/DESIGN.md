# Branna Addis Library API — Design Document

## 1. The Domain
Branna Addis Library operates public reading branches across Bole, Piassa, and Kazanchis in Addis Ababa.
A Member registers with an Ethiopian mobile phone number and password to browse the catalogue across all branches.
Each Book belongs to one Branch and holds a fixed number of physical TotalCopies.
A Member requests a Loan for an available Book, which starts in the Requested state.
A Librarian checks out a Requested loan to the Member and later marks it Returned or Overdue.
A Member or Librarian may cancel a loan only before it has been checked out.

## 2. The Workflow
Requested -> CheckedOut -> Returned
   \-> Cancelled           (before CheckedOut only)
               \-> Overdue -> Returned (marked by Librarian if past DueUtc)

## 3. The Hard Thing
Two members requesting to borrow the last available copy of the same book at the exact same moment.
Reading the active loan count and inserting a new loan are separate steps; without synchronization, both pass the check and over-allocate the book's copies.
Exactly one request must succeed (201 Created), and the second must receive 409 Conflict (NO_COPIES_AVAILABLE).

## 4. Scope
| Band | Features |
| :--- | :--- |
| **Must have** | Browse branches and books, register/login/refresh/logout, request/checkout/cancel/return loans, concurrency lock on last copy, role & resource authorization |
| **Should have** | Paging and filtering books by branch, category, and search text; marking loans overdue; async notification queue with fake `.eml` outbox |
| **Could have** | Book cover image upload per title, SMS reminder 24h before `DueUtc` |
| **Will not have** | **Late-fee billing/TeleBirr fines** (payment processing is a separate bounded problem), **Inter-branch book transfers** (inventory logistics requires a separate workflow), **Staff self-registration** (librarian accounts are seeded/provisioned by ops, never open to public registration) |

## 5. The Route Table
| Method & Path | Who | Success | Failures |
| :--- | :--- | :--- | :--- |
| `GET /api/v1/health/live` | Anyone | 200 | — |
| `GET /api/v1/health/ready` | Anyone | 200 | 503 |
| `POST /api/v1/auth/register` | Anyone | 201 | 400, 409, 429 |
| `POST /api/v1/auth/login` | Anyone | 200 | 400, 401, 429 |
| `POST /api/v1/auth/refresh` | Anyone | 200 | 400, 401 |
| `POST /api/v1/auth/logout` | Any authenticated | 204 | 400, 401 |
| `GET /api/v1/branches` | Anyone | 200 | — |
| `GET /api/v1/branches/{id:int}/books` | Anyone | 200 | 404 |
| `GET /api/v1/books` | Anyone | 200 | — |
| `GET /api/v1/books/{id:int}` | Anyone | 200 | 404 |
| `POST /api/v1/books` | Librarian | 201 | 400, 401, 403, 409, 429 |
| `POST /api/v1/loans` | Member | 201 | 400, 401, 403, 404, 409, 429 |
| `GET /api/v1/loans/{id:int}` | Owner, Librarian | 200 | 401, 403, 404 |
| `GET /api/v1/me/loans` | Any authenticated | 200 | 401 |
| `PATCH /api/v1/loans/{id:int}/checkout` | Librarian | 200 | 401, 403, 404, 409 |
| `PATCH /api/v1/loans/{id:int}/return` | Librarian | 200 | 401, 403, 404, 409 |
| `PATCH /api/v1/loans/{id:int}/cancel` | Owner, Librarian | 200 | 401, 403, 404, 409 |
| `PATCH /api/v1/loans/{id:int}/overdue` | Librarian | 200 | 401, 403, 404, 409 |

## 6. The Error Catalogue
| Code | Status | Means | The client should |
| :--- | :--- | :--- | :--- |
| `VALIDATION_FAILED` | 400 | Request body or parameters failed validation | Show field-level errors |
| `RESOURCE_NOT_FOUND` | 404 | The requested branch, book, or loan does not exist | Show not-found message and refresh list |
| `NO_COPIES_AVAILABLE` | 409 | All copies of the book are currently loaned or requested | Refresh book availability or offer another branch |
| `ALREADY_BORROWED` | 409 | Caller already has an active request or loan for this book | Show existing loan in `/me/loans` |
| `ILLEGAL_TRANSITION` | 409 | Specific state conflict (`ALREADY_CHECKED_OUT`, `ALREADY_RETURNED`, `ALREADY_CANCELLED`, `NOT_CHECKED_OUT`) | Refresh loan state |
| `PHONE_ALREADY_REGISTERED` | 409 | An account with that Ethiopian phone number already exists | Prompt user to log in instead |
| `NOT_YOUR_LOAN` | 403 | Caller is not the owner of this loan or a Librarian | Do not retry |
| `INVALID_CREDENTIALS` | 401 | Phone or password is wrong, or refresh token is invalid | Prompt re-login |
| `RATE_LIMITED` | 429 | Too many requests sent in the window | Wait for `Retry-After` seconds |

## 7. The Permission Matrix
| Resource / Action | Anyone | Member | Librarian | Enforcement |
| :--- | :--- | :--- | :--- | :--- |
| Browse branches & books | Allow | Allow | Allow | `[AllowAnonymous]` |
| Add book (`POST /books`) | Deny (401) | Deny (403) | Allow | `[Authorize(Roles = "Librarian")]` |
| Request loan (`POST /loans`) | Deny (401) | Allow | Deny (403) | `[Authorize(Roles = "Member")]` |
| Read loan (`GET /loans/{id}`) | Deny (401) | Own only | Allow | `MemberOwnsLoanHandler` + `LibrarianLoanHandler` |
| Read own loans (`GET /me/loans`) | Deny (401) | Allow (own) | Allow (own) | `[Authorize]` + `CurrentUserId()` |
| Cancel loan (`PATCH /loans/{id}/cancel`) | Deny (401) | Own only | Allow | `MemberOwnsLoanHandler` + `LibrarianLoanHandler` |
| Checkout / Return / Overdue | Deny (401) | Deny (403) | Allow | `[Authorize(Roles = "Librarian")]` + `LibrarianLoanHandler` |

## 8. The Data Model
- `User`: `Id`, `Phone (unique)`, `PasswordHash`, `FullName`, `Role`, `CreatedUtc`
- `Branch`: `Id`, `Name`, `Area` (`Bole`, `Piassa`, `Kazanchis`)
- `Book`: `Id`, `Title`, `Author`, `Isbn (unique)`, `Category`, `BranchId -> Branch`, `TotalCopies`, `PublishedYear`
- `Loan`: `Id`, `BookId -> Book`, `MemberId -> User`, `Status`, `RequestedUtc`, `DueUtc`, `ReturnedUtc?`, `CancelledUtc?`
- `RefreshToken`: `Token`, `UserId -> User`, `ExpiresUtc`, `RevokedUtc?`, `ReplacedBy?`

**Invariants:**
1. Active loans (`Requested`, `CheckedOut`, `Overdue`) for a `BookId` must never exceed `Book.TotalCopies`.
2. A Member may hold at most one active loan (`Requested`, `CheckedOut`, `Overdue`) per `BookId`.
3. Only the borrowing Member or a Librarian may view a Loan; only a Librarian may check out, return, or mark a Loan overdue.

## 9. The Build Plan & Risk Register
- **Day 72 (Build I):** Scaffold, vertical slice (`GET /books`), entities, in-memory singleton repositories with Ethiopian seed data, `Result<T>`, `Errors`, `ToResponse`, unauthenticated core endpoints, concurrency lock.
- **Day 73 (Build II):** `User` + `RefreshToken`, register/login/refresh/logout, `[Authorize]` + `FallbackPolicy`, delete `memberId` query placeholders, resource handlers, 6-area security pass, `SECURITY.md`.
- **Day 74 (Build III):** Hard thing concurrency verification, `ILoanNotifier` + `FileLoanNotifier` + `Features:Notifications` flag + `Channel<T>` `BackgroundService`, logging pass, Swagger completeness + `openapi.json`, 12-scenario Postman/Newman suite, failure drill, `README.md`, clean-clone test.

| Risk | Signal | Mitigation |
| :--- | :--- | :--- |
| Scope too large | Day 72 ends with core CRUD unfinished | Drop `Could have` band immediately |
| Hard thing defeats you | Day 74 lunchtime and lock/test fails | Ship simple lock version and document limit in `README.md` |
| Provider fails | Stuck configuring SMTP credentials | Use `FileLoanNotifier` fake; `Features:Notifications` defaults to `false` |
| Security left to end | Day 74 and controllers lack `[Authorize]` | Freeze feature work; complete security pass before docs |
| No tests written | Day 74 and Postman collection empty | Write the 12 scenarios first, then fix any failures they expose |
```

---