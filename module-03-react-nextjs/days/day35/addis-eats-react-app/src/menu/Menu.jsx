import React, { useState } from "react";
import { Link, useParams, useSearchParams } from "react-router-dom";
import { useFetch } from "../hooks/useFetch";
import { fetchDishes, fetchSpecials } from "../api/dishesApi";
import { Spinner } from "../ui/Spinner";
import { Modal } from "../ui/Modal";
import { useCartStore } from "../cart/cartStore";

export function Home() {
    const { data: specials, loading } = useFetch(fetchSpecials);
    const addItem = useCartStore((state) => state.addItem);
    const [quickViewDish, setQuickViewDish] = useState(null);

    return (
        <div className="space-y-12">
            <div className="text-center py-16 bg-gradient-to-b from-orange-50 to-transparent rounded-3xl p-8">
                <span className="bg-orange-100 text-orange-800 text-xs font-bold px-3 py-1 rounded-full uppercase tracking-wider">
                    Authentic Habesha Cuisine
                </span>
                <h1 className="text-4xl md:text-5xl font-black mt-4 tracking-tight">Taste the Heart of Addis Ababa</h1>
                <p className="text-gray-600 mt-3 max-w-xl mx-auto text-base">
                    Slow-simmered wats, crisp prime tibs, and pure organic ingredients delivered directly to your destination.
                </p>
                <div className="mt-8">
                    <Link to="/menu" className="bg-orange-600 text-white font-semibold px-8 py-3.5 rounded-xl shadow-lg hover:bg-orange-700 transition">
                        Explore Full Menu
                    </Link>
                </div>
            </div>

            <div>
                <h2 className="text-2xl font-bold mb-6">Today's Chef Specials</h2>
                {loading ? <Spinner /> : (
                    <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
                        {specials?.map((dish) => (
                            <div key={dish.id} className="bg-white rounded-2xl border border-gray-100 shadow-sm p-5 flex flex-col justify-between hover:shadow-md transition">
                                <div>
                                    <div className="flex justify-between items-start mb-2">
                                        <span className="text-xs font-medium text-orange-600 bg-orange-50 px-2.5 py-1 rounded-md">{dish.category}</span>
                                        <span className="text-xs font-bold text-gray-500">{dish.spiceLevel}</span>
                                    </div>
                                    <h3 className="font-bold text-lg">{dish.nameEn}</h3>
                                    <p className="text-xs text-gray-400 font-medium mb-2">{dish.nameAm}</p>
                                    <p className="text-gray-600 text-sm line-clamp-2">{dish.description}</p>
                                </div>
                                <div className="mt-6 pt-4 border-t flex justify-between items-center">
                                    <span className="font-black text-orange-600 text-lg">{dish.priceETB} ETB</span>
                                    <div className="space-x-2">
                                        <button
                                            onClick={() => setQuickViewDish(dish)}
                                            className="text-xs font-semibold bg-gray-100 text-gray-700 px-3 py-2 rounded-lg hover:bg-gray-200 transition"
                                        >
                                            Quick View
                                        </button>
                                        <button
                                            onClick={() => addItem({ id: dish.id, name: dish.nameEn, price: dish.priceETB })}
                                            className="text-xs font-semibold bg-orange-600 text-white px-3 py-2 rounded-lg hover:bg-orange-700 transition"
                                        >
                                            Add
                                        </button>
                                    </div>
                                </div>
                            </div>
                        ))}
                    </div>
                )}
            </div>

            {quickViewDish && (
                <Modal onClose={() => setQuickViewDish(null)}>
                    <span className="text-xs font-bold bg-orange-100 text-orange-800 px-2.5 py-1 rounded-md">{quickViewDish.category}</span>
                    <h3 className="text-2xl font-black mt-3">{quickViewDish.nameEn} ({quickViewDish.nameAm})</h3>
                    <p className="text-gray-600 mt-2 text-sm leading-relaxed">{quickViewDish.description}</p>
                    <div className="mt-4 p-3 bg-gray-50 rounded-xl text-xs text-gray-600">
                        <strong>Ingredients:</strong> {quickViewDish.ingredients.join(", ")}
                    </div>
                    <div className="mt-6 flex justify-between items-center">
                        <span className="text-xl font-black text-orange-600">{quickViewDish.priceETB} ETB</span>
                        <button
                            onClick={() => {
                                addItem({ id: quickViewDish.id, name: quickViewDish.nameEn, price: quickViewDish.priceETB });
                                setQuickViewDish(null);
                            }}
                            className="bg-orange-600 text-white px-5 py-2.5 rounded-xl font-semibold hover:bg-orange-700 transition"
                        >
                            Add to Cart
                        </button>
                    </div>
                </Modal>
            )}
        </div>
    );
}

export function Menu() {
    const { data: dishes, loading, error } = useFetch(fetchDishes);
    const [searchParams, setSearchParams] = useSearchParams();
    const selectedCategory = searchParams.get("category") || "All";
    const addItem = useCartStore((state) => state.addItem);

    if (loading) return <Spinner />;
    if (error) throw new Error(error);

    const categories = ["All", ...new Set(dishes.map((d) => d.category))];
    const filteredDishes = selectedCategory === "All"
        ? dishes
        : dishes.filter((d) => d.category === selectedCategory);

    return (
        <div>
            <h2 className="text-3xl font-black mb-6">Addis Menu Catalog</h2>
            <div className="flex gap-2 mb-8 overflow-x-auto pb-2">
                {categories.map((cat) => (
                    <button
                        key={cat}
                        onClick={() => setSearchParams(cat === "All" ? {} : { category: cat })}
                        className={`px-5 py-2.5 rounded-xl text-sm font-semibold whitespace-nowrap transition ${
                            selectedCategory === cat ? "bg-orange-600 text-white shadow-md" : "bg-white border border-gray-200 text-gray-700 hover:bg-gray-50"
                        }`}
                    >
                        {cat}
                    </button>
                ))}
            </div>

            <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
                {filteredDishes.map((dish) => (
                    <div key={dish.id} className="bg-white rounded-2xl border border-gray-100 shadow-sm p-6 flex flex-col justify-between hover:shadow-md transition">
                        <div>
                            <div className="flex justify-between items-center mb-3">
                                <span className="text-xs font-semibold bg-gray-100 text-gray-600 px-2.5 py-1 rounded-md">{dish.spiceLevel}</span>
                                {dish.isFasting && <span className="text-xs font-semibold bg-green-50 text-green-700 px-2 py-0.5 rounded">Fasting / Vegan</span>}
                            </div>
                            <Link to={`/menu/${dish.id}`} className="font-bold text-xl hover:text-orange-600 block">
                                {dish.nameEn}
                            </Link>
                            <p className="text-xs text-gray-400 font-medium mb-3">{dish.nameAm}</p>
                            <p className="text-gray-600 text-sm leading-relaxed line-clamp-3">{dish.description}</p>
                        </div>
                        <div className="mt-6 pt-4 border-t flex justify-between items-center">
                            <span className="font-black text-orange-600 text-lg">{dish.priceETB} ETB</span>
                            <button
                                onClick={() => addItem({ id: dish.id, name: dish.nameEn, price: dish.priceETB })}
                                className="bg-orange-50 text-orange-700 border border-orange-200 px-4 py-2 rounded-xl text-xs font-bold hover:bg-orange-100 transition"
                            >
                                + Add to Order
                            </button>
                        </div>
                    </div>
                ))}
            </div>
        </div>
    );
}

export function DishDetail() {
    const { id } = useParams();
    const { data: dishes, loading, error } = useFetch(fetchDishes);
    const addItem = useCartStore((state) => state.addItem);

    if (loading) return <Spinner />;
    if (error) throw new Error(error);

    const dish = dishes?.find((d) => d.id === id);

    if (!dish) {
        return <div className="text-center py-20 text-gray-500 font-medium">Selected dish could not be found.</div>;
    }

    return (
        <div className="max-w-2xl mx-auto bg-white rounded-3xl border border-gray-100 shadow-sm p-8">
            <div className="flex justify-between items-start mb-4">
                <span className="text-xs font-bold bg-orange-100 text-orange-800 px-3 py-1 rounded-lg">{dish.category}</span>
                <span className="text-sm font-bold text-gray-500">{dish.spiceLevel}</span>
            </div>
            <h1 className="text-3xl font-black">{dish.nameEn}</h1>
            <p className="text-sm text-gray-400 font-medium mt-1">{dish.nameAm} • {dish.servings}</p>

            <p className="text-gray-700 mt-6 text-base leading-relaxed">{dish.description}</p>

            <div className="mt-6 p-4 bg-gray-50 rounded-2xl text-sm text-gray-600">
                <strong className="block text-gray-900 mb-1">Authentic Ingredients:</strong>
                {dish.ingredients.join(" • ")}
            </div>

            <div className="mt-8 pt-6 border-t flex justify-between items-center">
                <span className="text-2xl font-black text-orange-600">{dish.priceETB} ETB</span>
                <button
                    onClick={() => addItem({ id: dish.id, name: dish.nameEn, price: dish.priceETB })}
                    className="bg-orange-600 text-white py-3 px-8 rounded-xl font-bold hover:bg-orange-700 transition shadow-lg"
                >
                    Add to Cart
                </button>
            </div>
        </div>
    );
}