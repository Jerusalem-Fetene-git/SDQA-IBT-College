# Addis Eats 🇪🇹

> A modern, responsive food-ordering frontend application tailored for Addis Ababa, built with React, Vite, Tailwind CSS, and React Router DOM.
---
Project URL: https://addis-eats-react-app.vercel.app/
---

## 📋 Overview
**Addis Eats** is a complete single-page application (SPA) allowing users to explore authentic local dishes, filter menus dynamically through query parameters, manage a persistent order cart, and safely proceed through a validated, guarded checkout flow. 

This project is built as part of the **IBT College Canada CodeOps Full Stack Development** program (Module 3: Frontend React & Next.js Mini-Project).

---

## 🛣️ Route Map & Screen Specifications

| Screen Name | Route Path | Parameters / Query | Description & Key Functionality |
| :--- | :--- | :--- | :--- |
| **Home** | `/` | None | Landing view featuring specials and a direct link to the menu. |
| **Menu** | `/menu` | `?category=...` | Displays fetched dishes with live filtering stored directly in the URL query string. |
| **Dish Detail** | `/menu/:id` | `:id` (Dynamic) | Detailed view of a specific dish with an "Add to Order" action. |
| **Cart** | `/cart` | None | Order lines view showing running ETB (Ethiopian Birr) totals and item adjustments. |
| **Checkout** | `/checkout` | None | **Guarded & Protected** form featuring field validations and touched-state error tracking. |
| **Not Found** | `*` | Any invalid path | Catch-all error message route with a quick navigation link back home. |

---

## 🛠️ Required Technical Features & Implementation
- **Composed Components & Props:** Clean component hierarchy passing data down via props with unique list keys.
- **State & Events:** Controlled form inputs with live validation feedback on the checkout page.
- **Asynchronous Effects:** Data loading via a custom `useFetch` hook handling mounting cleanup and race conditions.
- **Global / Store State:** Cart state persistence using local storage synchronization.
- **Protected Routing & Guards:** `RequireAuth` context wrapper restricting unauthorized checkout navigation.
- **Performance & Fault Tolerance:** Error boundaries to catch component rendering crashes and lazy-loaded route splitting via `React.lazy` and `Suspense`.

---

## 📁 Project Structure (Feature-Based Architecture)

```text
src/
├── api/
│   └── dishesApi.js          # API data fetching helpers
├── assets/ 
├── auth/
│   ├── AuthContext.jsx       # Authentication session provider
│   └── RequireAuth.jsx
|   └── Login.jsx
|   └── RequireAuth.jsx
|   └── Signup.jsx
|   └── authSchema.js
|   └── authStore.js     # Guarded route wrapper component
├── cart/
│   └── cartStore.js
|   └── Cart.jsx         # Cart management logic and local storage sync
├── checkout/
│   └── Checkout.jsx
|   └── checkoutSchema.js         # Validated multi-field checkout form
├── data/
|   └── menu.json
|   └── specials.json
├── hooks/
│   └── useFetch.js           # Reusable data-fetching hook with unmount cleanup
├── menu/
│   └── Menu.jsx              # Home, Menu list, category filtering & Dish detail components
├── ui/
│   ├── ErrorBoundary.jsx     # React error boundary component fallback
│   ├── Layout.jsx            # Main app shell layout (Header, Nav, Outlet, Footer)
│   ├── Spinner.jsx           # Loading state indicator
│   └── Modal.jsx             # Reusable modal shell wrapper
├── App.jsx                   # Route declarations and top-level composition
├── main.jsx                  # React application entry point
└── index.css                 # Global styles and Tailwind configuration 

```

## Getting Started & Installation

If you want to contribute to this project, please follow these steps to set up and run the project locally from a fresh clone.

---

### Prerequisites

Ensure you have Node.js (v18 or higher recommended) installed on your machine.

### 1. Clone the Repository

```bash
git clone https://github.com/Jerusalem-Fetene/SDQA-IBT-College.git
mkdir day35
cd day35

```
---
This application uses React (with Vite), React Router DOM for routing, and Tailwind CSS (via CDN for simplicity, or standard modular CSS) to handle styling. Here below is the installation guide:

---

### 2. create React Project

```bash
day35> 
day35>npm create vite@latest addis-eats-react-app template -- --react

```
### 3. Install Dependencies

```bash
npm install
```
### 4. Install React-Router
```bash
npm install react-router-dom
```

### 5: Install the correct Tailwind package

Run this command in your terminal to install Tailwind and its Vite plugin[2]:
```bash
npm install tailwindcss @tailwindcss/vite

```
### 6: Configure vite.config.js
Open your root vite.config.js and make sure it includes the Tailwind plugin[2]:
```bash
import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';
import tailwindcss from '@tailwindcss/vite';

export default defineConfig({
  plugins: [
    react(),
    tailwindcss(),
  ],
});
```
---
### 7. Format src/index.css correctly
Open your src/index.css file and ensure it only contains this single line at the top[1]:
```bash
@import "tailwindcss";
```
### 8. Run the Development Server

```bash
npm run dev
```
Open your browser and navigate to http://localhost:5173 (or the local port provided in your terminal).

---
## 📱 App Mockups & Screenshots

Here is a quick visual walkthrough of the Addis Eats interface:

### 1. Home & Menu Screen
<img width="1345" height="683" alt="home" src="https://github.com/user-attachments/assets/333f854f-8a63-44da-ad3b-0284d53e5760" />

<img width="1365" height="722" alt="menu" src="https://github.com/user-attachments/assets/5965771d-13b5-4daa-a610-9796562f29cb" />

### 2. Cart Detail & Ordering
<img width="1360" height="705" alt="cart" src="https://github.com/user-attachments/assets/dd39dfd3-91f3-4267-a687-6879d55c90e6" />


### 3. Validated Checkout Form
<img width="1359" height="700" alt="signup" src="https://github.com/user-attachments/assets/0b571056-8ae0-40a6-a7d2-0846ac95fcb8" />

<img width="1343" height="691" alt="login" src="https://github.com/user-attachments/assets/e3181291-1d4b-4925-836f-045d288c556f" />
<img width="1347" height="673" alt="order" src="https://github.com/user-attachments/assets/f120bb59-fa34-48a7-9d58-58154af4cb35" />

<img width="1366" height="680" alt="customer" src="https://github.com/user-attachments/assets/7c4a6db2-c003-4489-b4c1-046f85a7b299" />

---

## 🧪 Testing Failure Paths & Definition of Done

To verify robustness against the project meets its requirements, the following scenarios are tested:

* **Network Throttling:** Open browser DevTools, switch network profile to Slow 3G, and reload the menu to confirm a clean loading spinner displays.
* **Empty States:** Filter by a non-existent category or empty dataset to verify friendly placeholder messages instead of blank application crashes.
* **Guarded Navigation:** Attempt to visit `/checkout` directly while signed out to verify seamless redirection to the sign-in prompt.
* **Invalid Routes:** Enter a nonsense URL like `/random-path` to verify the `NotFound` fallback screen renders correctly.

## 👥 Author

* **Developed by:** Jerusalem F., MSc
* **Program:** CodeOps Full Stack Software Development and QA Engineering — IBT College, Toronto, Canada
