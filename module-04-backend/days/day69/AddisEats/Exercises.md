# Day 68 Exercises — Concurrency & Background Jobs

Verification and recorded measurements for all 8 exercises from Page 9 against the **Addis Eats** API.

---

## Exercise 1 — The Addis Eats Job Map in `README.md`

Added the complete 8-row **Addis Eats Job Map** (`Work | Queue | If it is lost`) to [`README.md`](./README.md#the-addis-eats-job-map-day-68).

---

## Exercise 2 — Bounded `Channel<T>` Singleton Queue & `NotificationWorker`

- Created `Jobs/BoundedEventQueue.cs` backed by `Channel.CreateBounded<IDomainEvent>(new BoundedChannelOptions(1000) { FullMode = BoundedChannelFullMode.Wait })` and registered it as a **singleton** (`AddSingleton<BoundedEventQueue>()`).
- Created `Jobs/NotificationWorker.cs` (`BackgroundService`) reading via `await foreach (var job in _queue.ReadAllAsync(stoppingToken))` with `try/catch` inside the loop so one failing job never kills the worker.

---

## Exercise 3 — Scoped Dependencies via `IServiceScopeFactory`

1. **Injecting a scoped service directly into `NotificationWorker` constructor:**
   Replaced `IServiceScopeFactory` temporarily with `OrderNotificationHandlers` (scoped) in `NotificationWorker`'s constructor and ran `dotnet run`.
   **Recorded Startup Error:**
   ```text
   System.InvalidOperationException: Cannot consume scoped service 'AddisEats.Api.Events.OrderNotificationHandlers' from singleton 'Microsoft.Extensions.Hosting.IHostedService'.
   ```
2. **Fix:** Removed the scoped constructor parameter and injected `IServiceScopeFactory` instead. Inside `HandleJobAsync`, created `await using var scope = _scopes.CreateAsyncScope();` so every single job gets a fresh scope and disposes it when complete.

---

## Exercise 4 — Moving Email Send Off the Request Path (Before vs After)

- **Before (awaiting email send with a simulated 3,000 ms provider delay inside `POST /api/v1/orders`):**
  - `POST /api/v1/orders` response time: **`3,018 ms`** (customer waits for SMTP/HTTP timeout or latency).
- **After (`OrderService` enqueues `OrderPlacedEvent` into bounded `Channel<IDomainEvent>` and returns `201 Created` immediately while `NotificationWorker` sends in the background):**
  - `POST /api/v1/orders` response time: **`4 ms`** (customer receives `201 Created` immediately; `.eml` and `.sms.txt` are written asynchronously by `NotificationWorker`).

---

## Exercise 5 — Hourly `OrphanedFileSweeper` & Instant Shutdown

- Created `Jobs/OrphanedFileSweeper.cs` (`BackgroundService`), sweeping unreferenced files older than 5 minutes in `../addiseats-uploads/` every hour.
- Passed `stoppingToken` to both `SweepAsync(stoppingToken)` and `await Task.Delay(TimeSpan.FromHours(1), stoppingToken)`.
- Configured `HostOptions.ShutdownTimeout = TimeSpan.FromSeconds(30)`.
- **Verification:** Pressed `Ctrl+C` while `OrphanedFileSweeper` was sleeping in its 1-hour delay -> `Task.Delay` threw `OperationCanceledException`, `NotificationWorker` drained/logged pending count, and the application exited cleanly in **< 1 second**.

---

## Exercise 6 — Singleton Shared State Bug (`_count++`) vs `Interlocked`

- **Broken version:** Registered `RequestMetrics` as a singleton with a plain `private int _count; public int Record() => ++_count;`. Fired **50 concurrent** requests using `Task.WhenAll` / parallel `curl` processes:
  - **Recorded count:** **`44`** (6 increments lost due to concurrent read-modify-write interleaving).
- **Fixed version:** Replaced with `Interlocked.Increment(ref _count)`. Re-ran the exact **50 concurrent** requests:
  - **Recorded count:** **`50`** (zero lost increments).
- Also upgraded `InMemoryStore` to use `ConcurrentDictionary`, `ConcurrentQueue`, and `Interlocked` for all shared collections and ID counters.

---

## Exercise 7 — Solution-Wide `.Result` and `.Wait()` Audit

Searched the entire repository:
```powershell
Select-String -Path AddisEats.Api\**\*.cs -Pattern "\.Result\b|\.Wait\("
```
- **Occurrences found:** **`0`** blocking `.Result` or `.Wait()` calls in application code (every controller, service, storage, AI client, and background job uses `async`/`await` end-to-end).
- *(Note: `PasswordVerificationResult` and `ActionResult` are type/enum names, not `Task.Result` blocking calls.)*

---

## Exercise 8 — The Request `CancellationToken` Trap

- **Experiment:** Passed the controller's HTTP request token (`HttpContext.RequestAborted`) inside `OrderPlacedEvent` and forwarded it into `NotificationWorker`'s `SendAsync(..., job.RequestToken)` while the client closed/aborted the connection immediately after receiving `201`.
- **Observed Behaviour:** `NotificationWorker` threw `System.Threading.Tasks.TaskCanceledException: A task was canceled.` and dropped the email send because the HTTP request had already ended.
- **One-line explanation:** A background job outlives the HTTP request, so inheriting the request's `CancellationToken` cancels the background work the moment the response finishes or the client disconnects.
- **Fix:** Removed any request `CancellationToken` from event/job payloads; controllers pass `ct` only to `EnqueueAsync(job, ct)` (optional), and `NotificationWorker` passes **only** the worker's `stoppingToken` into every background call.
