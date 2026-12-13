# Addis Eats API — Week 14 Event-Driven Notifications

Event-driven notification pipeline supporting **Email** (`FileEmailSender` -> `.eml` outbox) and **SMS** (`FileSmsSender` -> normalized `+251` outbox), with HTML/plain-text templates, HTML encoding, Addis Ababa (`UTC+3`) formatting, exponential backoff retries, idempotency keys, dead-letter tracking, and user preferences.

---

## Notification Matrix

| Event | Customer | Restaurant | Courier | Transactional (`AlwaysSend`) |
| :--- | :--- | :--- | :--- | :---: |
| **Order placed** (`OrderPlaced`) | Email + SMS | Email | — | Yes |
| **Order accepted** *(future)* | SMS | — | — | No (`OrderStatus`) |
| **Order rejected** *(future)* | Email + SMS | — | — | Yes |
| **Courier assigned** *(future)* | SMS | — | SMS | No (`OrderStatus`) |
| **Out for delivery** (`OrderOutForDelivery`) | SMS | — | — | No (`OrderStatus`) |
| **Delivered** (`OrderDelivered`) | Email | Email (daily digest) | — | No (`OrderStatus`) |
| **Order cancelled** (`OrderCancelled`) | Email | Email | SMS if assigned | Yes |
| **Payment failed** *(future)* | Email + SMS | — | — | Yes |

> All seed addresses use `@example.com`. Outbox files (`addiseats-outbox/`) and credentials (`user-secrets`) are excluded from Git. Two sample `.eml` files are committed under [`docs/`](./docs/).

See [`EXERCISE.md`](./EXERCISE.md) for the step-by-step exercise solutions and verification records.
