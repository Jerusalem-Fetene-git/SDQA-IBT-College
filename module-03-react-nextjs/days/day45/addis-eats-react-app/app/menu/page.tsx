import { Metadata } from 'next';
import { DISHES } from '../lib/db';
import DishCard from '../components/DishCard';
import DebouncedSearch from '../components/DebouncedSearch';
import JsonLd from '../components/JsonLd';

export const metadata: Metadata = {
    title: 'Menu & Dishes',
    description: 'Explore traditional Ethiopian cuisine including spicy Doro Wat, prime beef Tibs, and fasting Beyaynetu.'
};

export default async function MenuPage({
    searchParams
}: {
    searchParams: Promise<{ q?: string }>;
}) {
    const { q } = await searchParams;
    const query = q?.toLowerCase() || '';

    const filteredDishes = DISHES.filter(d =>
        d.name.toLowerCase().includes(query) || d.category.toLowerCase().includes(query)
    );

    const restaurantSchema = {
        '@context': 'https://schema.org',
        '@type': 'Restaurant',
        name: 'Addis Eats',
        image: DISHES[0].image,
        servesCuisine: 'Ethiopian',
        hasMenu: {
            '@type': 'Menu',
            hasMenuItem: filteredDishes.map(d => ({
                '@type': 'MenuItem',
                name: d.name,
                description: d.description,
                offers: {
                    '@type': 'Offer',
                    price: d.price,
                    priceCurrency: 'ETB'
                }
            }))
        }
    };

    return (
        <div>
            <JsonLd data={restaurantSchema} />
            <div className="flex flex-col md:flex-row md:items-center justify-between pb-6 border-b border-stone-200">
                <div>
                    <h1 className="text-3xl font-extrabold">Our Menu</h1>
                    <p className="text-stone-500">Authentic Ethiopian dishes cooked to order.</p>
                </div>
                <DebouncedSearch />
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6 mt-6">
                {filteredDishes.length > 0 ? (
                    filteredDishes.map((dish, i) => (
                        <DishCard key={dish.id} dish={dish} priority={i === 0} />
                    ))
                ) : (
                    <p className="col-span-full text-stone-500 text-center py-12">No dishes match your search.</p>
                )}
            </div>
        </div>
    );
}