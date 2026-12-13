## Hub Security (SignalR — Day 66)

- **Hub Payloads:** Hub broadcasts push only minimal change DTOs (`OrderStatusChangedDto`: `OrderId`, `Status`, `Sequence`, `UpdatedAtUtc`) and never carry entities, tokens, phone numbers, addresses, or payment amounts.
- **Hub Group Authorization:** Every `Watch(orderId)` group join runs `IAuthorizationService.AuthorizeAsync(Context.User!, order, OrderOperations.Read)` and rejects unauthorized callers with `HubException("Not permitted.")`, while query-string JWT binding is strictly restricted to `/hubs` paths.