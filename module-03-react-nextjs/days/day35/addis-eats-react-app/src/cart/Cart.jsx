import React from "react";
import { Link } from "react-router-dom";
import { useCartStore } from "./cartStore";

export function Cart() {
    const { items, removeItem, clearCart } = useCartStore();
    const totalETB = items.reduce((sum, item) => sum + item.price * item.qty, 0);

    if (items.length === 0) {
        return (
            <div className="text-center py-20 bg-white rounded-3xl border border-gray-100 shadow-sm max-w-xl mx-auto p-8">
                <h2 className="text-2xl font-bold mb-2">Your Cart is Empty</h2>
                <p className="text-gray-500 mb-8 text-sm">Explore our signature menu items to build your Habesha feast.</p>
                <Link to="/menu" className="bg-orange-600 text-white px-8 py-3 rounded-xl font-semibold shadow hover:bg-orange-700 transition">Browse Menu</Link>
            </div>
        );
    }

    return (
        <div className="max-w-2xl mx-auto bg-white border border-gray-100 shadow-sm rounded-3xl p-8">
            <div className="flex justify-between items-center mb-6">
                <h2 className="text-2xl font-black">Your Current Order</h2>
                <button onClick={clearCart} className="text-xs font-semibold text-red-500 hover:underline">Clear Cart</button>
            </div>
            <div className="divide-y">
                {items.map((item) => (
                    <div key={item.id} className="py-4 flex justify-between items-center">
                        <div>
                            <h4 className="font-bold text-base">{item.name}</h4>
                            <p className="text-xs text-gray-500">{item.price} ETB &times; {item.qty}</p>
                        </div>
                        <div className="flex items-center gap-6">
                            <span className="font-black text-gray-900">{item.price * item.qty} ETB</span>
                            <button
                                onClick={() => removeItem(item.id)}
                                className="text-gray-400 hover:text-red-500 text-sm font-bold transition"
                            >
                                &times;
                            </button>
                        </div>
                    </div>
                ))}
            </div>
            <div className="border-t mt-6 pt-6 flex justify-between items-center text-xl font-black">
                <span>Total Sum:</span>
                <span className="text-orange-600">{totalETB} ETB</span>
            </div>
            <Link
                to="/checkout"
                className="block text-center mt-8 bg-orange-600 text-white py-3.5 rounded-xl font-bold shadow-lg shadow-orange-600/20 hover:bg-orange-700 transition"
            >
                Proceed to Secure Checkout
            </Link>
        </div>
    );
}