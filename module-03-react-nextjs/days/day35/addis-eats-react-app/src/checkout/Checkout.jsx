import React, { useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { useCartStore } from "../cart/cartStore";
import { checkoutSchema } from "./checkoutSchema";

export function Checkout() {
    const items = useCartStore((state) => state.items);
    const clearCart = useCartStore((state) => state.clearCart);
    const totalETB = items.reduce((sum, item) => sum + item.price * item.qty, 0);

    const [submitted, setSubmitted] = useState(false);

    // React Hook Form powered by Zod Schema Resolver
    const {
        register,
        handleSubmit,
        formState: { errors, isSubmitting },
    } = useForm({
        resolver: zodResolver(checkoutSchema),
        defaultValues: { name: "", phone: "", address: "", notes: "" },
    });

    const onSubmit = async (data) => {
        // Simulate API submission delay
        await new Promise((r) => setTimeout(r, 600));
        console.log("Validated Order Payload:", data, items);
        setSubmitted(true);
        clearCart();
    };

    if (submitted) {
        return (
            <div className="text-center py-12 bg-white rounded-3xl border border-gray-100 shadow-sm max-w-md mx-auto p-8">
                <h2 className="text-2xl font-bold text-green-600 mb-2">?? Order Confirmed!</h2>
                <p className="text-gray-600 text-sm">Your order is logged with our kitchen staff. Expect delivery soon.</p>
            </div>
        );
    }

    return (
        <div className="max-w-lg mx-auto bg-white border border-gray-100 shadow-sm rounded-3xl p-8">
            <h2 className="text-2xl font-black mb-1">Secure Checkout</h2>
            <p className="text-sm text-gray-500 mb-6">Total amount due: <span className="font-black text-orange-600">{totalETB} ETB</span></p>

            <form onSubmit={handleSubmit(onSubmit)} className="space-y-5" noValidate>
                <div>
                    <label className="block text-sm font-semibold text-gray-700 mb-1">Full Name</label>
                    <input
                        {...register("name")}
                        type="text"
                        className="w-full border border-gray-300 rounded-xl p-3 text-sm outline-none focus:ring-2 focus:ring-orange-500"
                    />
                    {errors.name && <p className="text-red-500 text-xs mt-1" role="alert">{errors.name.message}</p>}
                </div>

                <div>
                    <label className="block text-sm font-semibold text-gray-700 mb-1">TeleBirr Phone Number</label>
                    <input
                        {...register("phone")}
                        type="text"
                        placeholder="09... or +2519..."
                        className="w-full border border-gray-300 rounded-xl p-3 text-sm outline-none focus:ring-2 focus:ring-orange-500"
                    />
                    {errors.phone && <p className="text-red-500 text-xs mt-1" role="alert">{errors.phone.message}</p>}
                </div>

                <div>
                    <label className="block text-sm font-semibold text-gray-700 mb-1">Delivery Address (Addis Ababa)</label>
                    <textarea
                        {...register("address")}
                        rows="2"
                        placeholder="Bole, near Edna Mall..."
                        className="w-full border border-gray-300 rounded-xl p-3 text-sm outline-none focus:ring-2 focus:ring-orange-500"
                    />
                    {errors.address && <p className="text-red-500 text-xs mt-1" role="alert">{errors.address.message}</p>}
                </div>

                <button
                    type="submit"
                    disabled={isSubmitting || items.length === 0}
                    className="w-full bg-orange-600 text-white py-3.5 rounded-xl font-bold shadow-lg shadow-orange-600/20 hover:bg-orange-700 transition disabled:opacity-50"
                >
                    {isSubmitting ? "Processing Order..." : `Pay & Place Order (${totalETB} ETB)`}
                </button>
            </form>
        </div>
    );
}