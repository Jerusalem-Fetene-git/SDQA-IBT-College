// app/menu/DishCard.tsx
import Image from "next/image";
import Link from "next/link";

interface Dish {
  id: string;
  name: string;
  description: string;
  price: number;
  currency: string;
  category: string;
  image?: string;
}

export default function DishCard({ dish }: { dish: Dish }) {
  return (
    <div className="border border-gray-200 p-4 rounded-xl bg-white shadow-sm flex flex-col justify-between">
      <div>
        <div className="relative h-48 w-full mb-4 rounded-lg overflow-hidden bg-gray-100">
          <Image
            src={dish.image || "/dishes/doro-wat.jpg"}
            alt={`${dish.name} - Traditional Ethiopian dish`}
            width={400}
            height={300}
            sizes="(max-width: 768px) 100vw, (max-width: 1200px) 50vw, 400px"
            className="object-cover"
          />
        </div>
        <span className="text-xs bg-orange-100 text-orange-800 px-2.5 py-1 rounded-full font-semibold">
          {dish.category}
        </span>
        <h3 className="text-xl font-bold mt-2">{dish.name}</h3>
        <p className="text-gray-600 text-sm mt-1 line-clamp-2">{dish.description}</p>
      </div>
      <div className="mt-4 flex items-center justify-between border-t pt-3">
        <span className="font-bold text-green-600">{dish.price} {dish.currency}</span>
        <Link
          href={`/menu/${dish.id}`}
          className="text-sm bg-orange-600 text-white px-3 py-1.5 rounded-md hover:bg-orange-700 transition"
        >
          Details
        </Link>
      </div>
    </div>
  );
}