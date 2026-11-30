// src/Menu.jsx
import { useState } from "react";
import { menuDishes } from "./data";
import { CategoryBar } from "./CategoryBar";
import { DishList } from "./DishList";
import { OrderForm } from "./OrderForm";

export function Menu() {
  // 1. Lifted state for category filtering
  const [category, setCategory] = useState("All");

  // 2. State for tracking cumulative total cost in ETB
  const [total, setTotal] = useState(0);

  function handleAddToOrder(price) {
    setTotal(prevTotal => prevTotal + price);
  }

  // Derived state: Filter dishes depending on active category selection
  const shownDishes = category === "All"
    ? menuDishes
    : menuDishes.filter(d => d.category === category);

  return (
    <div style={{ padding: "20px", fontFamily: "sans-serif" }}>
      <h1>Addis Eats Menu</h1>
      
      {/* Running Total Display */}
      <div style={{ background: "#eef2f3", padding: "10px", marginBottom: "15px" }}>
        <h2>Running Order Total: {total} ETB</h2>
      </div>

      {/* Category Selection Bar */}
      <CategoryBar selected={category} onSelect={setCategory} />

      {/* Rendered Dish List based on Filter */}
      <DishList dishes={shownDishes} onAddToOrder={handleAddToOrder} />

      {/* Controlled Form Component */}
      <OrderForm />
    </div>
  );
}