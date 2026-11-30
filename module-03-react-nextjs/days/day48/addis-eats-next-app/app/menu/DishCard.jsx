// app/menu/DishCard.jsx
"use client";

export default function DishCard({ dish, onSelectDish, onQuickAdd, isAdding }) {
  return (
    <article className="group relative bg-white border border-slate-200 rounded-2xl p-4 shadow-sm hover:border-slate-300 transition-all flex flex-col justify-between">
      {/* 
        The whole card is clickable via a primary button with native keyboard focus.
        No clickable <div> warning signs (Slide 8).
      */}
      <button
        type="button"
        onClick={() => onSelectDish(dish)}
        className="text-left w-full rounded-lg focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-indigo-600 focus-visible:ring-offset-2"
        aria-label={`View details for ${dish.name}, priced at ETB ${dish.price}`}
      >
        <div className="flex items-start justify-between gap-3">
          <div>
            <h3 className="text-base font-semibold text-slate-900 group-hover:text-indigo-600 transition-colors">
              {dish.name}
            </h3>
            <p className="text-xs text-slate-500 mt-1 line-clamp-2">
              {dish.description}
            </p>
          </div>
          <span className="shrink-0 text-sm font-bold text-slate-900 bg-slate-50 px-2.5 py-1 rounded-md border border-slate-100">
            ETB {dish.price}
          </span>
        </div>
      </button>

      {/* Action footer with minimum 44x44px touch target (Slide 12) */}
      <div className="mt-4 pt-3 border-t border-slate-100 flex items-center justify-between">
        <span className="text-xs font-medium text-slate-400">
          {dish.category}
        </span>

        {/* 
          Nested button: stopPropagation ensures clicking 'Add' 
          does NOT trigger onSelectDish on the card wrapper (Slide 8).
        */}
        <button
          type="button"
          disabled={isAdding}
          onClick={(e) => {
            e.stopPropagation();
            onQuickAdd(dish);
          }}
          className="min-h-[44px] min-w-[44px] px-4 py-2.5 bg-indigo-50 hover:bg-indigo-100 active:bg-indigo-200 text-indigo-700 text-xs font-semibold rounded-lg transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-indigo-600 focus-visible:ring-offset-2 disabled:opacity-50 disabled:cursor-not-allowed flex items-center justify-center gap-1.5"
          aria-label={`Add ${dish.name} to cart`}
        >
          {isAdding ? (
            <span className="inline-block w-4 h-4 border-2 border-indigo-600 border-t-transparent rounded-full animate-spin" />
          ) : (
            <>
              <span>+</span>
              <span>Add</span>
            </>
          )}
        </button>
      </div>
    </article>
  );
}