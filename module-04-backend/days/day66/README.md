---

## Real-Time Hub Surface (`/hubs/orders`)

| Surface | Type | Auth / Authorization | Payload / Behaviour |
| :--- | :--- | :--- | :--- |
| `/hubs/orders` | SignalR Hub | `[Authorize]` + JWT via `?access_token=` (scoped to `/hubs` only) | Refuses unauthenticated connections (`401`). |
| `Watch(int orderId)` | Client -> Server invoke | `OrderOperations.Read` (`OrderOwnerHandler` / `OrderRestaurantHandler` / `OrderCourierHandler`) | Adds `ConnectionId` to `order-{orderId}` or throws `HubException("Not permitted.")`. |
| `OrderStatusChanged` | Server -> Client push | Pushed only to authorized `order-{orderId}` group | Sends `OrderStatusChangedDto(orderId, status, sequence, updatedAtUtc)` — no entities, tokens, or PII. |

### Cross-Account Hub Watch Verification (Exercise 5)
When **Dawit** (Customer 2) authenticated with his own valid JWT and invoked `Watch(91)` on **Almaz's** order (`91`), `OrderHub` ran `IAuthorizationService.AuthorizeAsync(Context.User!, order, OrderOperations.Read)`, denied membership, and returned `HubException: Not permitted.` to the client—preventing Dawit from joining group `order-91` or receiving any live status events.

### Scaling Out Beyond One Instance (Exercise 8)
If two instances of this API run behind a load balancer without help, Almaz's WebSocket may be held in memory by **Server A** while the restaurant's `PATCH /api/v1/orders/91/status` hits **Server B**. When Server B pushes to group `order-91`, it only knows about connections on Server B, so Almaz on Server A receives nothing and the feature appears to fail intermittently in production.

The fix is a **SignalR backplane**—for example `builder.Services.AddSignalR().AddStackExchangeRedis(...)` (or Azure SignalR Service). Every API server publishes hub messages to Redis, and every server delivers incoming Redis messages to its own connected sockets so updates reach the customer no matter which instance handled the HTTP request.