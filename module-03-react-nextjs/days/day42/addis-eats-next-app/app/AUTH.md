# Authentication & Authorization Architecture — Addis Eats

| Route / Action | Protected By Layer | What Each Layer Proves / Accomplishes |
| :--- | :--- | :--- |
| `/menu`, `/menu/[id]` | Nothing (Public) | Indexable public static/ISR routes. No authentication barriers required. |
| `/checkout`, `/orders` | 1. Middleware (`middleware.js`)<br>2. Page / Layout Component<br>3. Action / Handler level | • **Middleware:** Fast edge check verifying the `session` cookie exists; redirects unauthenticated users to `/signin?next=...`<br>• **Page:** Re-verifies cookie claims server-side.<br>• **Action/Write:** Enforces strict server authorization (checks session owner against database record before writing/canceling). |
| `/kitchen` | Server-Side Role Check | Restricts access exclusively to users with `user.role === 'staff'`. Checked securely on the server, not hidden via UI layout components. |