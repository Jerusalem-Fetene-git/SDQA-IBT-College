import Link from "next/link";

export default function CheckoutPage() {
  return (
    <main className="p-8 max-w-2xl mx-auto">
      <h1 className="text-3xl font-bold">Checkout</h1>
      <p className="text-gray-600 mt-2">Please log in to finalize your Addis Eats order.</p>
      <Link href="/" className="mt-4 inline-block text-blue-600 underline">Return Home</Link>
    </main>
  );
}