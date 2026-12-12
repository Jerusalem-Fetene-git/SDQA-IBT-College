---

### How This Project Fits the Day 71 Targets

| Dimension | Day 71 Target | Branna Addis Library API |
| :--- | :--- | :--- |
| **Core Entities** | 3 to 5 | **4** domain entities (`User`, `Branch`, `Book`, `Loan`) + `RefreshToken` |
| **Roles** | 2 or 3 | **2** (`Member`, `Librarian`) |
| **Endpoints** | 15 to 25 | **18** endpoints |
| **External Dependencies** | 2 or 3 | **2** (Email/Notification outbox behind `ILoanNotifier` + `BackgroundService` queue, and Readiness Health Checks) |
| **Workflow with States** | 1 workflow, 4–6 states | **1** (`LoanStatus`: `Requested` $\to$ `CheckedOut` $\to$ `Returned`, plus `Cancelled` and `Overdue` — **5 states**) |
| **The One Hard Thing** | Exactly 1 | **Preventing double-borrowing of the last available copy** under concurrent requests (`409 NO_COPIES_AVAILABLE`) |
| **Ethiopian Context** | Domain, data, examples | Addis Ababa branches (*Bole*, *Piassa*, *Kazanchis*), Ethiopian titles/authors, `0911xxxxxx` phones, UTC stored / Addis edge display |

---