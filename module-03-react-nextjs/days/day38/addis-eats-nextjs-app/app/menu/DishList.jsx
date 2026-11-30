import Link from "next/link";

export default function DishList({ dishes }) {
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