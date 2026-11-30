// src/Menu.jsx
import React, { useState, useEffect, useRef } from "react";
import { loadDishes } from "./api";
import { DishList } from "./DishList";

export function Menu() {
  const [category, setCategory] = useState("All");
  const [dishes, setDishes] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  // Ref to target the search/filter input element for auto-focusing
  const searchInputRef = useRef(null);

  // Auto-focus search input on initial mount
  useEffect(() => {
    if (searchInputRef.current) {
      searchInputRef.current.focus();
    }
  }, []);

  // Fetch data with useEffect, dependent on category changes
  useEffect(() => {
    const ctrl = new AbortController();
    setLoading(true);
    setError(null);

    loadDishes(category, ctrl.signal)
      .then(data => {
        setDishes(data);
      })
      .catch(e => {
        if (e.name !== "AbortError") {
          setError(e.message);
        }
      })
      .finally(() => {
        setLoading(false);
      });

    // Cleanup function: abort ongoing request if component unmounts or category changes
    return () => ctrl.abort();
  }, [category]);

  // Early returns handling loading, error, and data display priority order
  if (loading) return <p>Loading the menu...</p>;
  if (error) return <p className="err" style={{ color: "red" }}>Error: {error}</p>;

  return (
    <div style={{ padding: "20px", fontFamily: "sans-serif" }}>
      <h1>Addis Eats Menu (API Connected)</h1>

      {/* Input element tied to useRef for auto-focusing */}
      <div style={{ marginBottom: "15px" }}>
        <input
          ref={searchInputRef}
          type="text"
          placeholder="Search menu items..."
          style={{ padding: "8px", width: "250px" }}
        />
      </div>

      {/* Category Filter Controls */}
      <div style={{ marginBottom: "20px" }}>
        {["All", "Main", "Vegan", "Grill"].map(cat => (
          <button
            key={cat}
            onClick={() => setCategory(cat)}
            style={{
              marginRight: "10px",
              padding: "6px 12px",
              background: category === cat ? "#0070f3" : "#e0e0e0",
              color: category === cat ? "#fff" : "#000",
              border: "none",
              borderRadius: "4px",
              cursor: "pointer"
            }}
          >
            {cat}
          </button>
        ))}
      </div>

      {/* Dish List Presentation Component */}
      <DishList dishes={dishes} />
    </div>
  );
}