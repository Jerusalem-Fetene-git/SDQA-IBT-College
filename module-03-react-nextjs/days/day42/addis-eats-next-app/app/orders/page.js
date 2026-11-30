// app/orders/page.js
import { getSession } from "@/lib/session";
import { redirect } from "next/navigation";
import { db } from "@/lib/db"; // From previous day mock DB

export default async function OrdersPage() {
  const user = await getSession();
  if (!user) redirect("/signin?next=/orders");

  // CRITICAL: Scoped query to the session user ID, never trusting a client param
  const allOrders = await db.order.findMany();
  const userOrders = allOrders.filter(o => o.userId === user.id);

  return (
    <main className="max-w-4xl mx-auto py-12 px-6">
      <h1 className="text-3xl font-bold mb-6">Your Orders, {user.name}</h1>
      {userOrders.length === 0 ? (
        <p className="text-gray-500">You have no active orders.</p>
      ) : (
        <div className="space-y-4">
          {userOrders.map((order) => (
            <div key={order.id} className="border p-4 rounded-xl bg-white shadow-sm flex justify-between items-center">
              <div>
                <p className="font-semibold">Order ID: {order.id}</p>
                <p className="text-sm text-gray-500">Dish ID: {order.dishId} (Qty: {order.quantity})</p>
              </div>
              <span className="px-3 py-1 rounded-full text-xs font-semibold bg-yellow-100 text-yellow-800">
                {order.status}
              </span>
            </div>
          ))}
        </div>
      )}
    </main>
  );
}