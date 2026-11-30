import Link from "next/link";
import { notFound } from "next/navigation";

async function getDish(slug) {
  try {
    const res = await fetch("https://addis-eats-backend.onrender.com/menu");
    if (!res.ok) return null;
    const data = await res.json();
    return data.data.find((item) => item.slug === slug) || null;
  } catch (error) {
    return null;
  }
}

export async function generateStaticParams() {
  try {
    const res = await fetch("https://addis-eats-backend.onrender.com/menu");
    const data = await res.json();
    return data.data.map((dish) => ({ id: dish.slug }));
  } catch (error) {
    return [];
  }
}

export default async function DishPage({ params }) {
  const { id } = params;
  const dish = await getDish(id);

  if (!dish) {
    notFound();
  }

  return (
    <main className="max-w-2xl mx-auto bg-white p-8 rounded-lg shadow-sm border mt-10">
      <div className="flex justify-between items-center text-sm mb-2">
        <span className="bg-amber-100 text-amber-800 px-2.5 py-1 rounded font-semibold">{dish.category}</span>
        <span className="text-green-700 font-bold text-lg">{dish.priceETB} ETB</span>
      </div>

      <h1 className="text-3xl font-bold text-gray-900">{dish.nameEn}</h1>
      <h2 className="text-xl text-gray-500 font-medium">{dish.nameAm}</h2>

      <p className="mt-4 text-gray-700 text-base leading-relaxed">{dish.description}</p>

      <div className="mt-6 border-t pt-4">
        <h4 className="font-semibold text-gray-900 mb-2">Ingredients:</h4>
        <ul className="list-disc list-inside text-sm text-gray-600 space-y-1">
          {dish.ingredients.map((ing, i) => (
            <li key={i}>{ing}</li>
          ))}
        </ul>
      </div>

      <div className="mt-6 bg-gray-50 p-3 rounded text-sm text-gray-700 flex justify-between">
        <span><strong>Portion:</strong> {dish.servings}</span>
        <span><strong>Spice Profile:</strong> {dish.spiceLevel}</span>
      </div>

      <div className="mt-8">
        <Link href="/menu" className="px-4 py-2 bg-gray-800 text-white rounded text-sm font-medium hover:bg-gray-700">
          &larr; Back to Menu Catalog
        </Link>
      </div>
    </main>
  );
}