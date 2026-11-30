// app/page.js
import Link from "next/link";
import { db } from "@/lib/db";

export default async function Home() {
  const dishes = await db.dish.findMany();
  const specials = dishes.slice(0, 2); // Pick first 2 as specials

  return (
    <main className="min-h-screen bg-gray-50 text-gray-800">
      {/* Hero Section */}
      <section className="bg-orange-600 text-white py-20 px-6 text-center">
        <h1 className="text-4xl md:text-6xl font-extrabold mb-4">Welcome to Addis Eats</h1>
        <p className="text-lg md:text-xl mb-6">Authentic Ethiopian cuisine delivered fresh to your door.</p>
        <Link
          href="/menu"
          className="bg-white text-orange-600 font-bold px-6 py-3 rounded-full shadow-lg hover:bg-gray-100 transition"
        >
          Explore Menu
        </Link>
      </section>

      {/* Today's Specials */}
      <section className="max-w-4xl mx-auto py-12 px-6">
        <h2 className="text-2xl font-bold mb-6">Today's Specials</h2>
        <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
          {specials.map((dish) => (
            <div key={dish.id} className="bg-white border p-4 rounded-xl shadow-sm">
              <h3 className="text-xl font-semibold">{dish.name}</h3>
              <p className="text-gray-600 text-sm mt-1">{dish.description}</p>
              <div className="mt-4 flex justify-between items-center">
                <span className="font-bold text-green-600">{dish.price} {dish.currency}</span>
                <Link href={`/menu/${dish.id}`} className="text-sm text-orange-600 font-medium hover:underline">
                  View Dish &rarr;
                </Link>
              </div>
            </div>
          ))}
        </div>
      </section>
    </main>
  );
}