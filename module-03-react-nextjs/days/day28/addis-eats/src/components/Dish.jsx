// src/Dish.jsx
import { useState } from "react";

export function Dish({ name, price, spicy, onAddToOrder }) {
  // Local state for tracking individual dish count
  const [count, setCount] = useState(0);

  function handleAdd() {
    setCount(prevCount => prevCount + 1);
    onAddToOrder(price); // Notify parent to update the running total
  }

  return (
    <div className="dish-card" style={{ border: "1px solid #ccc", padding: "10px", margin: "10px 0" }}>
      <h3>{name} {spicy && "🌶️"}</h3>
      <p>Price: {price} ETB</p>
      <p>Ordered: {count} times</p>
      <button onClick={handleAdd}>Add to Order</button>
    </div>
  );
}