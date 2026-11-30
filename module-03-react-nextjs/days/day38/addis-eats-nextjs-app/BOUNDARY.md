# Addis Eats - Component Boundaries Audit

| Component | Runs On | Why? |
| :--- | :--- | :--- |
| `app/layout.js` | Server | Root HTML document shell; wraps core configuration and layout providers via composition. |
| `app/providers.jsx` | Client | Manages global React Context store (`CartContext`) requiring persistent state hooks. |
| `app/page.js` | Server | Fetches featured specials from the API endpoint straight on the server side. |
| `app/menu/page.js` | Server | Awaits catalog data directly from the live backend server without client-side loops. |
| `app/menu/FilterShell.jsx` | Client | Manages active category filters using local component state (`useState`). |
| `app/menu/CategoryBar.jsx` | Client | Handles user touch/click events to trigger active category switching. |
| `app/menu/DishList.jsx` | Server | Renders pure template item markup directly from data; ships zero client script weight. |
| `app/menu/[id]/page.js` | Server | Prebuilds dynamic parameter targets and fetches individual item content from the backend. |

### First Load JS Analysis (`/menu` Route)
* **Before Code Split Optimization:** If data fetching hooks and layout filters were clumped inside high-level components or client files, the bundle size exceeded ~115 kB due to shared client code pipelines.
* **After Leaf Isolation:** By restricting `"use client"` exclusively to small bottom-layer leaves (`CategoryBar` and `FilterShell`) and passing data via server children slots, the First Load JS metric for `/menu` drops significantly since `DishList` ships **0 kB** of browser JavaScript.