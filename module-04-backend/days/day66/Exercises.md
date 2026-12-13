# Day 66 Exercises — WebSockets & Real-Time (SignalR)

Verification and answers for all 8 exercises from Pages 8–9 against the **Addis Eats** API.

---

## Exercise 1 — `OrderHub` with `[Authorize]` at `/hubs/orders`

- Registered SignalR in `Program.cs` (`builder.Services.AddSignalR()`).
- Created `Hubs/OrderHub.cs` decorated with `[Authorize]`.
- Mapped the hub alongside controllers: `app.MapHub<OrderHub>("/hubs/orders");`.
- **Verification:** Connecting without an access token to `https://localhost:7001/hubs/orders/negotiate?negotiateVersion=1` returned **`HTTP/1.1 401 Unauthorized`**, refusing the unauthenticated connection immediately.

---

## Exercise 2 — Query-String JWT Scoped to `/hubs`

Configured `JwtBearerEvents.OnMessageReceived` in `Program.cs` to read `access_token` from the query string only when `ctx.HttpContext.Request.Path.StartsWithSegments("/hubs")`.

**Why the path check matters:**
WebSockets cannot send an `Authorization` header during the browser handshake, so limiting query-string token extraction to `/hubs` ensures normal HTTP endpoints never accept bearer tokens in URLs where proxies, servers, and browsers log them.

---

## Exercise 3 — `Watch(int orderId)` and `OrderStatusChanged` Push

- Implemented `Watch(int orderId)` in `OrderHub` to add the caller's `Context.ConnectionId` to group `$"order-{orderId}"` (via `HubConstants.OrderGroup(orderId)`).
- Implemented `OrderNotifier` injecting `IHubContext<OrderHub>` (never the hub itself) and pushed `OrderStatusChangedDto(orderId, status, sequence, updatedAtUtc)` from `OrderNotificationHandlers` when `OrderStatusChangedEvent` fires.

---

## Exercise 4 — Module 3 Frontend Connection

Implemented `frontend/useOrderStatus.js` using `@microsoft/signalr`:
- Passes `accessTokenFactory: () => getAccessToken()` so every connect and reconnect retrieves a fresh JWT.
- Configures `.withAutomaticReconnect([0, 2000, 5000, 10000])`.
- Listens for `"OrderStatusChanged"` and updates the order status immediately in the UI when the restaurant calls `PATCH /api/v1/orders/91/status` without polling.

---

## Exercise 5 — Second Customer Attempting `Watch` (BOLA Over WebSockets)

- **Before adding the authorization check:**
  - Logged in as **Dawit** (`id = 2`) and invoked `connection.invoke("Watch", 91)` (Order `91` belongs to **Almaz**, `id = 1`).
  - Result: The call succeeded silently, Dawit joined group `order-91`, and he received live `OrderStatusChanged` broadcasts for Almaz's order (**Broken Object Level Authorization**).
- **After adding `OrderOperations.Read` check in `OrderHub.Watch`:**
  - Reused the Day 62 `IAuthorizationService` handler (`_auth.AuthorizeAsync(Context.User!, order, OrderOperations.Read)`).
  - Logged in as **Dawit** and invoked `connection.invoke("Watch", 91)` again.
  - Result: The hub threw **`HubException("Not permitted.")`**, which surfaced in the JS client as `Error: An unexpected error occurred invoking 'Watch' on the server. HubException: Not permitted.`, and Dawit was **not** added to `order-91`.

---

## Exercise 6 — Connection Drop & `onreconnected` Group Re-Join

- **Without `onreconnected`:** Briefly disabling the network in DevTools caused `withAutomaticReconnect` to reconnect with a **new `ConnectionId`**, leaving the socket open (`Connected`) but absent from group `order-91`—so subsequent status changes were never received.
- **With `onreconnected`:** Added `connection.onreconnected(async () => { await connection.invoke("Watch", orderId); ... })`. Repeating the network drop confirmed the client obtained a new `ConnectionId`, re-joined `order-91`, and resumed receiving live updates.

---

## Exercise 7 — HTTP Refetch on Reconnect

Added `await refetchOrderOverHttp()` inside `connection.onreconnected(...)` right after re-joining the group.

**What would have been missed without it:**
Any status updates broadcast while the socket was disconnected (at-most-once delivery) would be permanently missed, leaving the user looking at stale order status even after reconnecting.

---

## Exercise 8 — Two API Instances (Scale-Out & Backplane)

*(Also included in `README.md` as required.)*

If we run two instances of this API behind a load balancer without a backplane, SignalR connections are pinned in memory to whichever server handled the WebSocket handshake. Suppose Almaz opens the live order page and her socket connects to **Server A** (joining `order-91` inside Server A's local process memory), while the restaurant sends `PATCH /api/v1/orders/91/status` and the load balancer routes that HTTP request to **Server B**. Server B updates the database, raises `OrderStatusChanged`, and calls `_hub.Clients.Group("order-91").SendAsync(...)`—which only checks Server B's local connection table, finds nobody, and drops the notification while Almaz sees nothing.

The fix is called a **SignalR backplane** (such as **Redis** via `AddStackExchangeRedis(...)` or managed **Azure SignalR Service**). With a Redis backplane, every API instance publishes hub messages to Redis pub/sub, and every instance subscribes and forwards those messages to the WebSocket connections it currently holds, ensuring Almaz receives the update on Server A regardless of which server processed the `PATCH` request.
