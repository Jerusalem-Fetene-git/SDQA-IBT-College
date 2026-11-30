import { redirect } from 'next/navigation';
import Link from 'next/link';
import { verifySession } from '@/lib/auth';
import { ORDERS } from '@/lib/db';

export default async function OrdersPage() {
    // LAYER 2: Page-level session verification
    const session = await verifySession();
    if (!session) redirect('/signin?next=/orders');

    // LAYER 3: Scoped database query (never accepting an ID from query params)
    const userOrders = ORDERS.filter(o => o.userId === session.userId);

    return (
        <div>
            <h1 className="text-2xl font-bold mb-6">Your Orders</h1>
            {userOrders.length === 0 ? (
                <p className="text-stone-500">You haven't placed any orders yet.</p>
            ) : (
                <div className="space-y-4">
                    {userOrders.map(order => (
                        <div key={order.id} className="p-4 bg-white border border-stone-200 rounded-lg flex justify-between items-center">
                            <div>
                                <p className="font-bold">Order #{order.id}</p>
                                <p className="text-sm text-stone-500">{order.items.length} items • {order.total} ETB</p>
                            </div>
                            <div className="flex items-center gap-4">
                                <span className="text-xs font-semibold px-2 py-1 bg-stone-100 rounded">{order.status}</span>
                                <Link href={`/orders/${order.id}`} className="text-sm text-amber-700 font-semibold hover:underline">
                                    View Tracker ?
                                </Link>
                            </div>
                        </div>
                    ))}
                </div>
            )}
        </div>
    );
}