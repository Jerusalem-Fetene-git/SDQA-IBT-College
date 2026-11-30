import Link from "next/link";

export default function CartPage() {
  return (
    <main className="p-8 max-w-2xl mx-auto">
      <h1 className="text-3xl font-bold">Your Cart</h1>
      <p className="text-gray-600 mt-2">Your cart is currently empty.</p>
      <Link href="/menu" className="mt-4 inline-block text-blue-600 underline">Browse Menu</Link>
    </main>
  );
}