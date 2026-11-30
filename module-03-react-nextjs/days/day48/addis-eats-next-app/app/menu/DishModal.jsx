// app/menu/DishModal.jsx
"use client";

import { useEffect, useRef } from "react";

export default function DishModal({ dish, onClose, onAddToCart }) {
  const modalRef = useRef(null);

  // Close on Escape key (Slide 11 & 14)
  useEffect(() => {
    function handleKeyDown(e) {
      if (e.key === "Escape") {
        onClose();
      }
    }
    window.addEventListener("keydown", handleKeyDown);
    return () => window.removeEventListener("keydown", handleKeyDown);
  }, [onClose]);

  if (!dish) return null;

  return (
    <div
      role="dialog"
      aria-modal="true"
      aria-labelledby="modal-dish-title"
      className="fixed inset-0 z-50 bg-slate-900/50 backdrop-blur-sm flex items-center justify-center p-4"
      onClick={onClose}
    >
      {/* stopPropagation prevents modal container click from bubbling to backdrop */}
      <div
        ref={modalRef}
        onClick={(e) => e.stopPropagation()}
        className="bg-white w-full max-w-lg rounded-2xl p-6 shadow-xl border border-slate-200 relative animate-in fade-in zoom-in-95 duration-150"
      >
        <div className="flex justify-between items-start gap-4">
          <div>
            <h2 id="modal-dish-title" className="text-xl font-bold text-slate-900">
              {dish.name}
            </h2>
            <span className="inline-block text-xs font-semibold text-indigo-600 bg-indigo-50 px-2 py-0.5 rounded mt-1">
              {dish.category}
            </span>
          </div>

          <button
            type="button"
            onClick={onClose}
            className="min-h-[44px] min-w-[44px] flex items-center justify-center text-slate-400 hover:text-slate-600 rounded-lg focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-indigo-600"
            aria-label="Close dialog"
          >
            ✕
          </button>
        </div>

        <p className="text-slate-600 text-sm mt-4 leading-relaxed">
          {dish.description}
        </p>

        <div className="mt-6 pt-4 border-t border-slate-100 flex items-center justify-between">
          <div>
            <span className="text-xs text-slate-400 uppercase font-semibold">Price</span>
            <p className="text-lg font-extrabold text-slate-900">ETB {dish.price}</p>
          </div>

          <div className="flex gap-2">
            <button
              type="button"
              onClick={onClose}
              className="min-h-[44px] px-4 py-2 text-sm font-medium text-slate-600 hover:bg-slate-100 rounded-lg focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-indigo-600"
            >
              Cancel
            </button>
            <button
              type="button"
              onClick={() => {
                onAddToCart(dish);
                onClose();
              }}
              className="min-h-[44px] px-6 py-2 bg-indigo-600 hover:bg-indigo-700 active:bg-indigo-800 text-white text-sm font-semibold rounded-lg focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-indigo-600 focus-visible:ring-offset-2 transition"
            >
              Add to Order
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}