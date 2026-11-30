// app/page.tsx
import Link from "next/link";
import Image from "next/image";
import { db } from "@/lib/db"; // <--- Make sure this line is present at the very top!

export const metadata = {
  title: "Home",
  description: "Experience authentic Ethiopian traditional dishes delivered fast across Addis Ababa.",
  alternates: {
    canonical: "/",
  },
};

export default async function Home() {
  const dishes = await db.dish.findMany();
  const specials = dishes.slice(0, 2); 

  // ... rest of your code

  // Structured Data (JSON-LD) for Local Business / Restaurant
  const restaurantJsonLd = {
    "@context": "https://schema.org",
    "@type": "Restaurant",
    name: "Addis Eats",
    servesCuisine: "Ethiopian",
    priceRange: "$$",
    address: {
      "@type": "PostalAddress",
      addressLocality: "Addis Ababa",
      addressCountry: "ET",
    },
  };

  return (
    <main className="min-h-screen bg-gray-50 text-gray-900">
      {/* JSON-LD Script Injection */}
      <script
        type="application/ld+json"
        dangerouslySetInnerHTML={{ __html: JSON.stringify(restaurantJsonLd) }}
      />

      {/* Hero Section with Priority Image (Day 43 Optimisation) */}
      <section className="relative h-[450px] w-full bg-orange-950 flex items-center justify-center text-center text-white">
        <div className="absolute inset-0 z-0 opacity-40">
          <Image
            src="/dishes/doro-wat.jpg" // Fallback / hero asset path
            alt="Traditional Ethiopian food spread layout"
            fill
            priority
            sizes="100vw"
            className="object-cover"
          />
        </div>
        <div className="relative z-10 max-w-2xl px-4">
          <h1 className="text-4xl md:text-6xl font-extrabold mb-4 tracking-tight">Addis Eats</h1>
          <p className="text-lg md:text-xl mb-6 text-gray-200">
            Authentic Ethiopian cuisine delivered fresh to your door.
          </p>
          <Link
            href="/menu"
            className="bg-orange-600 text-white font-bold px-8 py-3.5 rounded-full shadow-lg hover:bg-orange-700 transition"
          >
            Explore Full Menu
          </Link>
        </div>
      </section>

      {/* Today's Featured Specials */}
      <section className="max-w-4xl mx-auto py-16 px-6">
        <div className="flex justify-between items-center mb-8">
          <h2 className="text-2xl font-bold tracking-tight">Today's Featured Specials</h2>
          <Link href="/menu" className="text-orange-600 font-semibold text-sm hover:underline">
            View All &rarr;
          </Link>
        </div>
        <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
          {specials.map((dish) => (
            <div key={dish.id} className="bg-white border border-gray-200 p-5 rounded-2xl shadow-sm flex flex-col justify-between">
              <div>
                <div className="relative h-40 w-full mb-4 rounded-xl overflow-hidden bg-gray-100">
                  <Image
                    src={dish.image || "/dishes/doro-wat.jpg"}
                    alt={dish.name}
                    width={400}
                    height={300}
                    sizes="(max-width: 768px) 100vw, 400px"
                    className="object-cover"
                  />
                </div>
                <h3 className="text-xl font-bold">{dish.name}</h3>
                <p className="text-gray-600 text-sm mt-1 line-clamp-2">{dish.description}</p>
              </div>
              <div className="mt-6 flex justify-between items-center border-t pt-4">
                <span className="font-bold text-green-600 text-lg">
                  {dish.price} {dish.currency}
                </span>
                <Link
                  href={`/menu/${dish.id}`}
                  className="bg-gray-900 text-white px-4 py-2 rounded-lg text-sm font-medium hover:bg-orange-600 transition"
                >
                  View Dish
                </Link>
              </div>
            </div>
          ))}
        </div>
      </section>
    </main>
  );
}