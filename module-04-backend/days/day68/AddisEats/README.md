---

## The Addis Eats Job Map (Day 68)

| Work | Queue | If it is lost |
| :--- | :--- | :--- |
| **Order confirmation email** | Durable *(Channel -> Jobs table in DB)* | Customer is not told |
| **Order confirmation SMS** | Durable | Customer is not told |
| **Restaurant new-order alert** | Durable | The food is not cooked |
| **Live status push** | None — direct | Screen updates late |
| **Complaint classification** | In-memory | Routed to the default queue |
| **Menu photo thumbnailing** | In-memory | Full image is served |
| **Orphaned file sweep** | Scheduled (hourly) | Disk grows slightly |
| **Restaurant daily digest** | Scheduled (`21:00` Addis time) | One digest is missed |

### Response Time Before vs After Moving Email Off the Request Path (Exercise 4)
- **Before (synchronous/awaited email inside `POST /api/v1/orders` with simulated 3s provider latency):** `3,018 ms`
- **After (enqueue into bounded `Channel<IDomainEvent>` and return `201 Created` immediately):** `4 ms`