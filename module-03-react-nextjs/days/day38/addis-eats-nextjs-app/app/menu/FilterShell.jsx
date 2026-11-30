"use client";

import { useState } from "react";
import CategoryBar from "./CategoryBar";

export default function FilterShell({ children }) {
  const [selectedCat, setSelectedCat] = useState("All");

  return (
    <div className="p-8 max-w-5xl mx-auto">
      <h1 className="text-3xl font-bold mb-2">Our Menu</h1>
      <p className="text-gray-600 mb-6">Explore our authentic selection of stews, grills, and beverages.</p>
      
      <CategoryBar selected={selectedCat} onSelect={setSelectedCat} />
      
      <div className="mt-6">
        {children}
      </div>
    </div>
  );
}