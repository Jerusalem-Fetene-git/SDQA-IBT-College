import Link from "next/link";

async function getSpecials() {
  try {
    const res = await fetch("https://addis-eats-backend.onrender.com/menu/specials", {
      next: { revalidate: 3600 },
    });
    if (!res.ok) throw new Error("Failed to fetch specials");
    const data = await res.json();
    return data.data || [];
  } catch (error) {
    console.error(error);
    return [];
  }
}

export default async function Home() {
  const specials = await getSpecials();

  return (
    <main className="p-8 max-w-4xl mx-auto">
      <h1 className="text-4xl font-bold text-amber-800">Welcome to Addis Eats</h1>
      <p className="mt-2 text-gray-600">Experience authentic, highland Ethiopian cuisine.</p>
      
      <div className="mt-6 flex gap-4">
        <Link href="/menu" className="px-4 py-2 bg-amber-700 text-white rounded font-medium">
          View Full Menu
        </Link>
        <Link href="/cart" className="px-4 py-2 bg-gray-200 text-gray-800 rounded font-medium">
          Cart
        </Link>
        <Link href="/checkout" className="px-4 py-2 bg-gray-200 text-gray-800 rounded font-medium">
          Checkout
        </Link>
      </div>

      <div className="mt-10">
        <h2 className="text-2xl font-semibold mb-4">Today's Specials</h2>
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          {specials.map((item) => (
            <div key={item.id} className="border p-4 rounded shadow-sm bg-white">
              <h3 className="font-bold text-lg">{item.nameEn} ({item.nameAm})</h3>
              <p className="text-sm text-amber-700 font-semibold">{item.priceETB} ETB</p>
              <p className="text-sm text-gray-600 mt-1">{item.description}</p>
              <Link href={`/menu/${item.slug}`} className="text-blue-600 text-sm underline mt-2 inline-block">
                View Dish Details &rarr;
              </Link>
            </div>
          ))}
        </div>
      </div>
    </main>
  );
}