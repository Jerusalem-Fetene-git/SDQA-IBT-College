// app/checkout/page.jsx
import OrderForm from "./OrderForm";
import Link from "next/link";

export default function CheckoutPage() {
  return (
    <div className="min-h-screen bg-slate-50 py-10 px-4">
      <div className="max-w-md mx-auto mb-6">
        <Link
          href="/menu"
          className="min-h-[44px] inline-flex items-center text-sm font-semibold text-indigo-600 hover:text-indigo-800 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-indigo-600 rounded"
        >
          ← Back to Menu
        </Link>
      </div>
      <OrderForm subtotal={8800} />
    </div>
  );
}