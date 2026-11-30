import { redirect } from 'next/navigation';
import { verifySession } from '@/lib/auth';
import { ORDERS } from '@/lib/db';
import { updateOrderStatus } from '@/app/actions/orders';

export default async function KitchenDashboard() {
    // Layer 2: Page role check
    const session = await verifySession();
    if (!session || session.role !== 'staff') {
        redirect('/signin?next=/kitchen');
    }

    const activeOrders = ORDERS.filter(o => o.status !== 'DELIVERED' && o.status !== 'CANCELLED');

    return (
        <div>
            <h1 className="text-2xl font-bold mb-2">Kitchen Dispatch Dashboard</h1>
            <p className="text-stone-500 mb-6">Staff role authenticated: {session.name}</p>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                {activeOrders.map(order => (
                    <div key={order.id} className="bg-white p-4 border border-stone-200 rounded-lg">
                        <div className="flex justify-between items-center mb-2">
                            <h3 className="font-bold">Order #{order.id} ({order.customerName})</h3>
                            <span className="text-xs font-semibold px-2 py-1 bg-amber-100 text-amber-800 rounded">{order.status}</span>
                        </div>
                        <ul className="text-sm list-disc list-inside mb-4 text-stone-600">
                            {order.items.map((i, idx) => (
                                <li key={idx}>{i.quantity}x {i.name}</li>
                            ))}
                        </ul>
                        <div className="flex gap-2">
                            <form action={updateOrderStatus.bind(null, order.id, 'ON_THE_WAY')}>
                                <button type="submit" className="text-xs bg-blue-600 text-white px-3 py-1.5 rounded hover:bg-blue-700">
                                    Mark Out for Delivery
                                </button>
                            </form>
                            <form action={updateOrderStatus.bind(null, order.id, 'DELIVERED')}>
                                <button type="submit" className="text-xs bg-green-600 text-white px-3 py-1.5 rounded hover:bg-green-700">
                                    Mark Delivered
                                </button>
                            </form>
                        </div>
                    </div>
                ))}
            </div>
        </div>
    );
}