// app/menu/page.jsx
"use client";

import { useState } from "react";
import DishCard from "./DishCard";
import DishModal from "./DishModal";
import Link from "next/link";

const DISHES = [
  { id: "d1", name: "Doro Wat", category: "Traditional", price: 3400, description: "Slow-simmered chicken drumsticks in rich berbere sauce with hard-boiled eggs." },
  { id: "d2", name: "Special Kitfo", category: "Beef", price: 5400, description: "Prime minced beef seasoned with niter kibbeh and mitmita, served with kocho and ayib." },
  { id: "d3", name: "Shiro Tegamino", category: "Vegetarian", price: 1800, description: "Spiced powdered chickpeas simmered in a clay pot with garlic and diced chili." },
  { id: "d4", name: "Derek Tibs", category: "Beef", price: 4200, description: "Crispy pan-fried beef cubes tossed with rosemary, sliced onions, and green peppers." }
];

export default function MenuPage() {
  const [selectedDish, setSelectedDish] = useState(null);
  const [cartCount, setCartCount] = useState(0);
  const [addingId, setAddingId] = useState(null);

  const handleQuickAdd = (dish) => {
    setAddingId(dish.id);
    setTimeout(() => {
      // Functional updater prevents race condition/stale closure (Slide 9)
      setCartCount((prev) => prev + 1);
      setAddingId(null);
    }, 300);
  };

  return (
    <div className="max-w-4xl mx-auto p-4 md:p-8">
      <header className="flex items-center justify-between pb-6 border-b border-slate-200">
        <div>
          <h1 className="text-2xl font-bold text-slate-900">Addis Eats Menu</h1>
          <p className="text-sm text-slate-500">Bole Sub-city Delivery Hub</p>
        </div>

        <Link
          href="/checkout"
          className="min-h-[44px] min-w-[44px] px-4 py-2.5 bg-indigo-600 hover:bg-indigo-700 text-white text-sm font-semibold rounded-lg flex items-center gap-2 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-indigo-600 focus-visible:ring-offset-2 transition"
          aria-label={`View checkout cart with ${cartCount} items`}
        >
          <span>Checkout</span>
          <span className="bg-white/20 text-white text-xs px-2 py-0.5 rounded-full font-bold">
            {cartCount}
          </span>
        </Link>
      </header>

      <section className="mt-8 grid grid-cols-1 sm:grid-cols-2 gap-4">
        {DISHES.map((dish) => (
          <DishCard
            key={dish.id}
            dish={dish}
            onSelectDish={(d) => setSelectedDish(d)}
            onQuickAdd={handleQuickAdd}
            isAdding={addingId === dish.id}
          />
        ))}
      </section>

      {/* Keyboard & Screen Reader Friendly Detail Modal */}
      <DishModal
        dish={selectedDish}
        onClose={() => setSelectedDish(null)}
        onAddToCart={(d) => handleQuickAdd(d)}
      />
    </div>
  );
}