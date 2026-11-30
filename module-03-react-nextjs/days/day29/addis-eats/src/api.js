// src/api.js
export async function loadDishes(category, signal) {
  const res = await fetch("/dishes.json", { signal });
  
  if (!res.ok) {
    throw new Error("Could not load the menu from the server.");
  }

  const data = await res.json();

  // Simulate category filtering from a backend or filter locally if needed
  if (category && category !== "All") {
    return data.filter(dish => dish.category === category);
  }

  return data;
}