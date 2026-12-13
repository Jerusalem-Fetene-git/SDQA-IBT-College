# Day 65 Exercises — Email & Notifications

Solutions and verification records for all 8 exercises from Pages 8–9 against the **Addis Eats** API.

---

## Exercise 1 — Notification Matrix in README

The full Notification Matrix covering every event our API raises (`OrderPlaced`, `OrderCancelled`, `OrderDelivered`, `OrderOutForDelivery`) has been added to [`README.md`](./README.md), specifying the exact channels for `Customer`, `Restaurant`, and `Courier`.

---

## Exercise 2 — `IEmailSender`, `EmailMessage`, and `FileEmailSender`

- Created `Notifications/IEmailSender.cs` with:
  ```csharp
  public record EmailMessage(
      string To,
      string Subject,
      string HtmlBody,
      string TextBody,
      string? ReplyTo = null,
      string? IdempotencyKey = null);

  public interface IEmailSender
  {
      Task<Result<string>> SendAsync(EmailMessage message, CancellationToken ct);
  }
  ```
- Because `EmailMessage` requires both `HtmlBody` and `TextBody`, no caller can accidentally send an HTML-only email.
- Implemented `FileEmailSender` writing MIME `multipart/alternative` `.eml` files to `../addiseats-outbox/` (which is listed in `.gitignore` and never committed).
- Registered in `Program.cs` as `AddScoped<IEmailSender, FileEmailSender>()`.

---

## Exercise 3 — `order-confirmed` HTML and Plain-Text Templates

- Created `Templates/order-confirmed.en.html` and `Templates/order-confirmed.en.txt` using `{{CustomerName}}`, `{{OrderRef}}`, `{{RestaurantName}}`, `{{TotalEtb}}`, and `{{PlacedAt}}`.
- Both templates present identical information (restaurant, order reference, total ETB, and Addis Ababa local timestamp) while keeping wording outside C# code.
- Verified rendering for seeded customer **Almaz** (`almaz@example.com`) produces both a readable `text/plain` part and a simple table-styled `text/html` part inside the `.eml` file (saved as [`docs/sample-order-confirmed.eml`](./docs/sample-order-confirmed.eml)).

---

## Exercise 4 — HTML Encoding Customer Name Containing HTML Tags

- Seeded customer **Meron** (`id = 3`, `meron.xss@example.com`) with `FullName`:
  ```text
  Meron <script>alert('xss')</script> Tadesse
  ```
- **Before encoding:** Substituting `FullName` raw into `<p>Dear {{CustomerName}},</p>` produced an executable `<script>` tag inside the HTML body.
- **After encoding (`TemplateRenderer.cs`):**
  - **HTML body** encodes every substituted value with `WebUtility.HtmlEncode(...)`:
    ```html
    <p>Dear Meron &lt;script&gt;alert(&#39;xss&#39;)&lt;/script&gt; Tadesse,</p>
    ```
  - **Plain-text body** strips HTML tags (`<[^>]*>`) rather than encoding entities so `&lt;` never leaks into plain-text readers:
    ```text
    Dear Meron alert('xss') Tadesse,
    ```
  - **Subject line** contains zero personal data (`"Addis Eats — Order Confirmed"`) and strips `\r`/`\n`/control characters to prevent header injection.
- Committed output sample in [`docs/sample-order-confirmed-html-encoded.eml`](./docs/sample-order-confirmed-html-encoded.eml).

---

## Exercise 5 — ETB Formatting & UTC-to-Addis Ababa Local Time Conversion

Implemented in `Notifications/Formatting.cs`:
- **Money:** `decimal` values are formatted once at the template edge with `ETB` after the number:
  ```csharp
  $"{totalEtb:N2} ETB" // e.g., 450.00 ETB
  ```
- **Time:** Stored in UTC (`DateTime.UtcNow`) and converted to `Africa/Addis_Ababa` (UTC+3 all year, with `E. Africa Standard Time` fallback):
  ```csharp
  local.ToString("HH:mm, d MMMM yyyy", CultureInfo.InvariantCulture)
  ```
- **Order Reference:** Formatted as `AE-{local:yyyy}-{order.Id:D4}` (e.g., `AE-2026-0093`) instead of raw database integer `93`.
- Confirmed in the generated `.eml` file that both HTML and plain-text bodies display the Addis local time (UTC+3) and two-decimal `ETB` total.

---

## Exercise 6 — Retry with Exponential Backoff & Idempotency Key

- Implemented exponential backoff (`1s -> 2s -> 4s -> 8s`, capped at **5 total attempts**) and deterministic per-notification idempotency keys (`"{EventType}:{OrderId}:{UserId}:{Channel}"`, e.g., `"OrderPlaced:93:4:email"`) inside `NotificationDispatcher` and `FileEmailSender`.
- **Simulated Timeout Test:** Seeded `retry.test@example.com` (`id = 4`), configured `FileEmailSender` to simulate a transient `PROVIDER_TIMEOUT` on the first **2 attempts** and succeed on **attempt 3**:
  - Attempt 1 -> `PROVIDER_TIMEOUT` (transient) -> waits `1s`
  - Attempt 2 -> `PROVIDER_TIMEOUT` (transient) -> waits `2s`
  - Attempt 3 -> `200 / Result.Ok(providerMessageId)` -> records `IdempotencyKey` as `Sent`
- **Verification:**
  - Inspected `../addiseats-outbox/` -> **exactly 1 `.eml` file** created for that order.
  - Re-running the same notification with the same `IdempotencyKey` returned the existing provider message ID immediately without writing a second `.eml` file.
  - Non-transient failures (`400 invalid address`, `401 bad credentials`, hard bounce) abort immediately without retrying and move to the dead-letter collection (`DeadLetters`).

---

## Exercise 7 — Decoupled `OrderPlaced` Event Outside `OrderService`

- Created `Services/OrderService.cs` containing the order placement, cancellation, and status-update logic.
- `OrderService` injects **only** `InMemoryStore` and `IEventBus`, and calls:
  ```csharp
  _events.Raise(new OrderPlacedEvent(order.Id));
  ```
- Confirmed `OrderService.cs` contains **zero references** to `IEmailSender`, `INotificationChannel`, `EmailMessage`, or `NotificationDispatcher`.
- `POST /api/v1/orders` returns `201 Created` immediately while `InMemoryEventBus` (`Channel<IDomainEvent>` + `BackgroundService`) dispatches the event asynchronously to `OrderNotificationHandlers` outside the HTTP request lifecycle.

---

## Exercise 8 — Order-Confirmed SMS Body, Character Count & Amharic Note

- **SMS Body (English, 107 characters):**
  ```text
  Addis Eats: order AE-2026-0093 confirmed.
  Lucy Kitchen, 450.00 ETB.
  Track status in your Addis Eats app.
  ```
- **Character Count:** **107 characters** (GSM-7 encoding -> **1 SMS segment**, since `107 <= 160`).
- **What happens in Amharic:** Because Amharic (`Ge'ez` script) requires UCS-2 / UTF-16 encoding instead of GSM-7, the single-SMS limit drops from **160 characters to 70 characters**, so a 107-character Amharic message is automatically split and billed as **2 SMS segments** (unless shortened to <= 70 characters).