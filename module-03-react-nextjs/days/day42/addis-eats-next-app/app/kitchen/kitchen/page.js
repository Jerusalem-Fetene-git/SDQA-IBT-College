// app/kitchen/page.js
import { getSession } from "@/lib/session";
import { redirect } from "next/navigation";
import { db } from "@/lib/db";

export default async function KitchenDashboard() {
  const user = await getSession();
  if (!user) redirect("/signin?next=/kitchen");

  // Server-side authorization role check
  if (user.role !== "staff") {
    return (
      <main className="max-w-xl mx-auto py-20 text-center">
        <h1 className="text-3xl font-bold text-red-600">Access Denied</h1>
        <p className="text-gray-600 mt-2">You do not have staff permissions to view the kitchen queue.</p>
      </main>
    );
  }

  const orders = await db.order.findMany();

  return (
    <main className="max-w-4xl mx-auto py-12 px-6">
      <h1 className="text-3xl font-bold mb-6">Staff Kitchen Queue</h1>
      <div className="space-y-3">
        {orders.map((order) => (
          <div key={order.id} className="border p-4 rounded-lg bg-white shadow-sm flex justify-between">
            <div>
              <p className="font-bold">Order #{order.id} — Customer: {order.name}</p>
              <p className="text-sm text-gray-600">Phone: {order.phone} | Dish: {order.dishId}</p>
            </div>
            <span className="bg-gray-100 px-3 py-1 rounded text-xs">{order.status}</span>
          </div>
        ))}
      </div>
    </main>
  );
}