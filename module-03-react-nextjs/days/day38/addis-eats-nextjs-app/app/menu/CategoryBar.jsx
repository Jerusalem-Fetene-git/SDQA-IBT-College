"use client";

export default function CategoryBar({ selected, onSelect }) {
  const categories = ["All", "Traditional Stews & Wat", "Tibs & Grills", "Raw & Cured Delicacies / Kitfo", "Fasting & Vegan / Tsom", "Beverages & Tej"];

  return (
    <div className="flex gap-2 overflow-x-auto pb-2">
      {categories.map((cat) => (
        <button
          key={cat}
          onClick={() => onSelect(cat)}
          className={`px-4 py-2 rounded-full text-sm font-medium whitespace-nowrap transition-colors ${
            selected === cat ? "bg-amber-800 text-white" : "bg-gray-100 text-gray-700 hover:bg-gray-200"
          }`}
        >
          {cat}
        </button>
      ))}
    </div>
  );
}