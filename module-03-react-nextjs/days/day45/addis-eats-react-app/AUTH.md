# AUTH.md — Access Control & Verification

## 1. Route & Action Protection Matrix

| Route / Action | Who May Access | Protected By | What Each Layer Proves |
|---|---|---|---|
| `/menu` | Public | None | Completely indexable and public SSR. |
| `/orders` | Account Owner | Layer 1 (Middleware) + Layer 2 (Page Session Check) + Layer 3 (Session-Scoped Query) | **Middleware**: Proves session cookie exists.<br>**Page**: Decodes session and verifies active user status.<br>**Query**: Fetches strictly `WHERE userId = session.userId`. |
| `/orders/[id]` | Order Owner | Layer 1 (Middleware) + Layer 2 (Page Session Check) + Layer 3 (Ownership Verification) | Proves visitor is logged in, and order record specifically belongs to their user ID. |
| `/kitchen` | Staff Only (`role: 'staff'`) | Layer 1 (Middleware) + Layer 2 (Page Role Check) + Layer 3 (Action Role Check) | Prevents ordinary customers from viewing kitchen queue or mutating meal statuses. |
| `cancelOrder()` (Action) | Order Owner | Server Action Check (Session verification + database record ownership match) | Action does not trust caller; extracts user ID from cookie and confirms ownership before mutation. |
| `updateOrderStatus()` (Action) | Staff Only | Server Action Check (Session extraction + role confirmation) | Re-validates staff privileges in code, refusing execution otherwise. |

---

## 2. The Three Verified Attacks

Run these directly from your browser devtools console while on the site:

### Attack 1: Signed-Out Action Execution
```javascript
// Test calling cancel order without a session cookie
await window.cancelOrderAction("ord_101");
// Result: { success: false, error: "401: Unauthorized. Please sign in." }
// Stopped by: lib/auth.ts (verifySession() line 32)