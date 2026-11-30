# Addis Eats — React Interactive Menu & Delivery App

An interactive food ordering application built as part of the **IBT College Full Stack Software Development** course (Day 28: State, Events, Controlled Inputs, and Lifting State Up).

---

## 🚀 Features & Implementation Details

1. **Stateful Components (`useState`)**
   - Each individual dish tracks its own order count locally using the `useState` hook.
   - The main container manages the active filter category and running order total.

2. **Handling Events & Arguments**
   - Utilizes `onClick` and `onChange` event props wrapped in arrow functions to pass arguments safely (e.g., dish prices and IDs) without triggering immediate execution on render.
   - Prevents default form reloads using `event.preventDefault()`.

3. **Controlled Inputs & Object State**
   - The checkout/delivery form (`OrderForm.jsx`) handles multiple fields (`name`, `phone`, `area`) using a **single state object** combined with computed property names (`[name]: value`) and spread syntax (`...form`).

4. **Live Validation & Derived State**
   - Form fields implement live validation (e.g., TeleBirr phone format matching `/^(?:\+251|0)9\d{8}$/`).
   - Validation status is derived on every render, dynamically driving error message displays and toggling the submit button's `disabled` state.

5. **Lifting State Up**
   - The category filter state is lifted to the closest common parent component (`Menu.jsx`) so that both the `<CategoryBar />` and `<DishList />` siblings remain synchronized.

---

## 📁 Project Structure

```text
src/
├── data.js             # Addis Eats menu dataset (id, name, price, category, spicy)
├── Dish.jsx            # Individual dish card component with local order count state
├── DishList.jsx        # Component rendering filtered arrays of dishes
├── CategoryBar.jsx     # Stateless category chips component receiving props from parent
├── OrderForm.jsx       # Controlled delivery form with real-time TeleBirr validation
└── Menu.jsx            # Parent component holding lifted state and running total calculation
```
## 🛠️ Getting Started & Installation
### 1. Clone the repository:
```bash
git clone https://github.com/Jerusalem-Fetene/addis-eats-react.git
cd addis-eats-react
```

### 2. Install dependencies:

```Bash
npm install

```
### 3. Run the development server:

```Bash
npm run dev
```
Open your browser: Navigate to http://localhost:5173 (or the port specified in your terminal) to view the interactive application.

---
## 💡 Key Lessons Practiced
- Props vs State: Props belong to the parent and are read-only; state belongs to the component itself and changes over time via setter functions.
- Immutability: State objects and arrays are never mutated directly; new copies are created using the spread operator (...) prior to calling setters.
- Component Communication: Data flows strictly downwards via props, while user actions flow upwards via callback function handlers.