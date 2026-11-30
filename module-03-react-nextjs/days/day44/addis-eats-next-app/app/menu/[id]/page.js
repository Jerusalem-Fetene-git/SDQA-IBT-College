// app/menu/page.js
import { db } from "@/lib/db";
import Link from "next/link";
import DishCard from "./DishCard"; // Reuses optimized Day 43 component

// Incremental Static Regeneration (ISR) - revalidates hourly
export const revalidate = 3600;

export const metadata = {
  title: "Menu",
  description: "Browse our selection of authentic main courses, vegetarian platters, and traditional delicacies.",
  alternates: {
    canonical: "/menu",
  },
  openGraph: {
    title: "Menu · Addis Eats",
    description: "Explore the full collection of traditional Ethiopian dishes.",
    url: "https://addiseats.et/menu",
  },
};

export default async function MenuPage({ searchParams }) {
  const resolvedParams = await searchParams;
  const categoryFilter = resolvedParams?.category;

  const dishes = await db.dish.findMany();
  const filteredDishes = categoryFilter
    ? dishes.filter((d) => d.category.toLowerCase() === categoryFilter.toLowerCase())
    : dishes;

  return (
    <main className="max-w-6xl mx-auto py-12 px-6">
      <div className="mb-8">
        <h1 className="text-3xl font-extrabold tracking-tight">Our Menu</h1>
        <p className="text-gray-600 mt-2">Prepared fresh using authentic spices and local ingredients.</p>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-3 gap-8">
        {/* Category Filter Sidebar Navigation */}
        <aside className="md:col-span-1 space-y-4">
          <h3 className="font-bold text-lg border-b pb-2">Categories</h3>
          <ul className="space-y-2 text-sm font-medium text-gray-600">
            <li>
              <Link href="/menu" className="block hover:text-orange-600 transition">All Dishes</Link>
            </li>
            <li>
              <link href="/menu?category=Main" className="block hover:text-orange-600 transition">Main Courses</link>
            </li>
            <li>
              <Link href="/menu?category=Vegetarian" className="block hover:text-orange-600 transition">Vegetarian / Fasting</Link>
            </li>
          </ul>
        </aside>

        {/* Dishes Grid Content */}
        <section className="md:col-span-2">
          {filteredDishes.length === 0 ? (
            <p className="text-gray-500">No dishes found in this category.</p>
          ) : (
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-6">
              {filteredDishes.map((dish) => (
                <DishCard key={dish.id} dish={dish} />
              ))}
            </div>
          )}
        </section>
      </div>
    </main>
  );
}