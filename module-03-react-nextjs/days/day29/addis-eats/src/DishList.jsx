// src/DishList.jsx
import React from "react";

export function DishList({ dishes }) {
  if (dishes.length === 0) {
    return <p>No dishes in this category yet.</p>;
  }

  return (
    <div className="dish-list">
      {dishes.map(d => (
        <div key={d.id} style={{ border: "1px solid #ddd", margin: "10px 0", padding: "10px" }}>
          <h4>{d.name} {d.spicy && "🌶️"}</h4>
          <p>{d.price} ETB — {d.category}</p>
        </div>
      ))}
    </div>
  );
}