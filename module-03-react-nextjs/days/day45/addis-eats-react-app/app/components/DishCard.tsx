import Image from 'next/image';
import { Dish } from '@/lib/db';

export default function DishCard({ dish, priority = false }: { dish: Dish; priority?: boolean }) {
    return (
        <div id={dish.id} className="border border-stone-200 rounded-xl overflow-hidden bg-white shadow-sm flex flex-col">
            <div className="relative w-full h-48 bg-stone-100">
                <Image
                    src={dish.image}
                    alt={dish.name}
                    fill
                    priority={priority}
                    sizes="(max-width: 768px) 100vw, 33vw"
                    className="object-cover"
                />
            </div>
            <div className="p-4 flex-1 flex flex-col justify-between">
                <div>
                    <div className="flex justify-between items-start mb-2">
                        <h3 className="font-bold text-lg">{dish.name}</h3>
                        <span className="font-bold text-amber-700">{dish.price} ETB</span>
                    </div>
                    <p className="text-sm text-stone-600 line-clamp-2">{dish.description}</p>
                </div>
                <button className="mt-4 w-full bg-amber-600 text-white py-2 rounded-md font-medium text-sm hover:bg-amber-700">
                    Add to Cart
                </button>
            </div>
        </div>
    );
}