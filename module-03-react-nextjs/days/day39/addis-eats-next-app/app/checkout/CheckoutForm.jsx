// app/checkout/CheckoutForm.jsx
"use client";

import { useActionState } from "react";
import { placeOrder } from "@/app/actions";

export default function CheckoutForm({ initialDishId }) {
  const [state, formAction, pending] = useActionState(placeOrder, null);

  return (
    <form action={formAction} className="space-y-4 max-w-md mx-auto p-6 border rounded shadow">
      <h2 className="text-2xl font-bold">Complete Your Order</h2>

      <input type="hidden" name="dishId" value={initialDishId || "dish_1"} />

      <div>
        <label className="block text-sm font-medium">Your Name</label>
        <input name="name" className="w-full border p-2 rounded" placeholder="Abebe Bikila" />
        {state?.fieldErrors?.name && <p className="text-red-500 text-xs mt-1">{state.fieldErrors.name[0]}</p>}
      </div>

      <div>
        <label className="block text-sm font-medium">Phone Number</label>
        <input name="phone" className="w-full border p-2 rounded" placeholder="0911223344" />
        {state?.fieldErrors?.phone && <p className="text-red-500 text-xs mt-1">{state.fieldErrors.phone[0]}</p>}
      </div>

      <div>
        <label className="block text-sm font-medium">Quantity</label>
        <input type="number" name="quantity" defaultValue={1} className="w-full border p-2 rounded" />
      </div>

      {state?.success && (
        <p className="text-green-600 font-medium">Order placed successfully! ID: {state.orderId}</p>
      )}

      <button
        type="submit"
        disabled={pending}
        className="w-full bg-blue-600 text-white p-2 rounded hover:bg-blue-700 disabled:bg-gray-400"
      >
        {pending ? "Sending..." : "Place Order"}
      </button>
    </form>
  );
}