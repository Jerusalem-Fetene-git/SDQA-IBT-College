---

#### `DATA.md`
```markdown
# DATA.md — Query & Fetching Architecture

Rule: *"Server unless the person triggers it."*

| Data | Where Fetched | Key / Method | Refresh / Invalidation Rule | Reasoning |
|---|---|---|---|---|
| Menu Items & Categories | **Server** (`app/menu/page.tsx`) | `getDishes(category, search)` | Public, static or ISR (`revalidate = 3600`) | Indexable by web crawlers, zero-JS SSR, fast LCP. |
| Order History | **Server** (`app/orders/page.tsx`) | `getOrdersForUser(session.userId)` | Dynamic server render on every request (`cache: 'no-store'`) | Private user data scoped exclusively to session cookie. |
| Order Status Tracker | **Server First**, then **Client Polled** (`app/orders/[id]/page.tsx`) | Server passes `initialData` into `<PolledOrderStatus />`, polls `/api/orders/[id]` every 4s | 4000ms polling while status !== 'DELIVERED' | Zero spinners on initial load; real-time client updates while food is prepared. |
| Menu Instant Search | **Client** (`components/DebouncedSearch.tsx`) | Custom 300ms debounce triggering router shallow push | Debounced 300ms timer on keystroke | Prevents 5 HTTP requests when typing a 5-letter dish name like "Tibs". |
| Cart State | **Client** Store | Local state / browser persistence | Local component state | Cart is ephemeral and belongs entirely on user device until checkout. |