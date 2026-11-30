// app/menu/page.js
import { db } from "@/lib/db";
import Link from "next/link";

export default async function MenuPage() {
  const dishes = await db.dish.findMany();

  return (
    <main className="p-8 max-w-4xl mx-auto">
      <h1 className="text-3xl font-bold mb-6">Addis Eats Menu</h1>
      <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
        {dishes.map((dish) => (
          <div key={dish.id} className="border p-4 rounded-lg shadow-sm">
            <h2 className="text-xl font-semibold">{dish.name}</h2>
            <p className="text-gray-600 text-sm mt-1">{dish.description}</p>
            <div className="flex justify-between items-center mt-4">
              <span className="font-bold text-green-600">
                {dish.price} {dish.currency}
              </span>
              <Link
                href={`/checkout?dishId=${dish.id}`}
                className="bg-orange-500 text-white px-4 py-2 rounded text-sm hover:bg-orange-600"
              >
                Order Now
              </Link>
            </div>
          </div>
        ))}
      </div>
    </main>
  );
}