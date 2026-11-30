import { Suspense } from "react";
import Link from "next/link";
import menuData from "@/data/menu.json";

// Strategy: ISR - Regenerate page at most once an hour
export const revalidate = 3600;

async function DishGrid() {
  // Simulate database/file latency for streaming demonstration
  await new Promise((resolve) => setTimeout(resolve, 1000));
  const dishes = menuData.data;

  return (
    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
      {dishes.map((dish) => (
        <div key={dish.id} className="bg-white border rounded-lg p-5 shadow-sm flex flex-col justify-between">
          <div>
            <div className="flex justify-between items-start">
              <span className="text-xs bg-amber-100 text-amber-800 px-2 py-0.5 rounded font-semibold">{dish.category}</span>
              <span className="text-green-700 font-bold text-sm">{dish.priceETB} ETB</span>
            </div>
            <h3 className="font-bold text-lg mt-2">{dish.nameEn}</h3>
            <p className="text-sm text-gray-500">{dish.nameAm}</p>
            <p className="text-sm text-gray-600 mt-2 line-clamp-2">{dish.description}</p>
          </div>
          <div className="mt-4 pt-3 border-t flex justify-between items-center text-xs">
            <span className="text-gray-500">{dish.spiceLevel}</span>
            <Link href={`/menu/${dish.slug}`} className="text-blue-600 font-semibold hover:underline">
              Details &rarr;
            </Link>
          </div>
        </div>
      ))}
    </div>
  );
}

function MenuSkeleton() {
  return (
    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6 animate-pulse">
      {[1, 2, 3, 4, 5, 6].map((n) => (
        <div key={n} className="bg-gray-200 h-48 rounded-lg"></div>
      ))}
    </div>
  );
}

export default function MenuPage() {
  return (
    <div>
      <h2 className="text-3xl font-bold mb-2">Authentic Menu Catalog</h2>
      <p className="text-gray-600 mb-6">Prepared fresh using heirloom recipes and spices imported directly from Addis Ababa.</p>
      
      {/* Streaming boundary: Sidebar renders instantly, dish cards stream in via Suspense */}
      <Suspense fallback={<MenuSkeleton />}>
        <DishGrid />
      </Suspense>
    </div>
  );
}