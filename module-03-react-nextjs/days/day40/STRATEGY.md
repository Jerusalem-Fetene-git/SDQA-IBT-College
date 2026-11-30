# Rendering Strategy — Addis Eats

| Route | Strategy | Reasoning |
| :--- | :--- | :--- |
| `/` | Static (`○`) | Landing page with today's specials; no user-specific data or requests required. |
| `/menu` | ISR (`●` with revalidate) | Dishes change a few times a day; cached for performance but stays fresh. |
| `/menu/[id]` | Static via Params (`●`) | Generated statically ahead of time using `generateStaticParams()` for fast delivery. |
| `/cart` | Client (`λ`) | Completely private to the browser tab's local user state/cart store. |
| `/checkout` | Dynamic (`λ`) | Processes user inputs, reads sessions, executes server actions, and handles security guards. |