import Link from "next/link";

export default function DishList({ dishes }) {
  return (
    <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
      {dishes.map((dish) => (
        <div key={dish.id} className="border p-4 rounded-lg bg-white shadow-sm flex flex-col justify-between">
          <div>
            <div className="flex justify-between items-start">
              <h3 className="font-bold text-lg">{dish.nameEn}</h3>
              <span className="text-xs bg-amber-100 text-amber-800 px-2 py-1 rounded">{dish.priceETB} ETB</span>
            </div>
            <p className="text-sm text-gray-500 font-medium">{dish.nameAm}</p>
            <p className="text-sm text-gray-600 mt-2 line-clamp-2">{dish.description}</p>
          </div>
          <div className="mt-4 pt-2 border-t flex justify-between items-center text-xs text-gray-500">
            <span>{dish.spiceLevel}</span>
            <Link href={`/menu/${dish.slug}`} className="text-blue-600 font-semibold hover:underline">
              View &rarr;
            </Link>
          </div>
        </div>
      ))}
    </div>
  );
}