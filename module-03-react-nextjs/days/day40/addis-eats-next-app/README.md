# Addis Eats - Next.js Foundation Project

## API Endpoints & Status Codes
- `GET /api/dishes` — Returns all menu dishes (**200 OK**)
- `GET /api/dishes/[id]` — Returns specific dish or standard error structure (**404 Not Found**)
- `POST /api/orders` — Validates order payload via shared Zod schema; returns field errors (**422 Unprocessable Entity**) or success (**201 Created**).

## Production Build Output (`npm run build`)
```text
Route (app)                              Size     First Load JS
┌ ○ /                                    1.1 kB        88 kB
├ ○ /menu                                2.6 kB        94 kB
├ ● /menu/[id]                           1.4 kB        90 kB
└ λ /checkout                            3.2 kB        97 kB