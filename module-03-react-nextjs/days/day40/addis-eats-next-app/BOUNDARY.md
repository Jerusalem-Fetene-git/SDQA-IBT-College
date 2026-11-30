# Server-Client Boundary Map — Addis Eats

| Component / File Path | Side | Reasoning / Role |
| :--- | :--- | :--- |
| `app/layout.js` | Server | Root shell structure; passes children layout directly down. |
| `components/Providers.jsx` | Client (`"use client"`) | Wraps application state context providers (Cart/Auth). |
| `app/menu/page.js` | Server | Awaits database response and renders dishes layout. |
| `components/CategoryBar.jsx` | Client (`"use client"`) | Interactive UI filter tracking active category selection state (`useState`). |
| `components/AddToCartButton.jsx`| Client (`"use client"`) | Handles click interactions and updates client-side local storage/cart. |
| `app/checkout/CheckoutForm.jsx` | Client (`"use client"`) | Manages form state, submission pending indicators, and validation feedback via `useActionState`. |