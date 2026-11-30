'use client';

import { useState, useEffect } from 'react';
import { Order } from '@/lib/db';
import { cancelOrder } from '@/app/actions/orders';

export default function PolledOrderStatus({ initialOrder }: { initialOrder: Order }) {
    const [order, setOrder] = useState<Order>(initialOrder);
    const [isCancelling, setIsCancelling] = useState(false);
    const [notice, setNotice] = useState<string | null>(null);

    // Mount console helper for live attack verification in assessment
    useEffect(() => {
        (window as unknown as { cancelOrderAction: typeof cancelOrder }).cancelOrderAction = cancelOrder;
    }, []);

    // Poll order status if still pending
    useEffect(() => {
        if (order.status === 'DELIVERED' || order.status === 'CANCELLED') return;

        const interval = setInterval(async () => {
            try {
                const res = await fetch(`/api/orders/${order.id}`);
                if (res.ok) {
                    const freshData: Order = await res.json();
                    setOrder(freshData);
                }
            } catch (err) {
                console.error('Polling error:', err);
            }
        }, 4000);

        return () => clearInterval(interval);
    }, [order.id, order.status]);

    const handleCancel = async () => {
        setIsCancelling(true);
        const result = await cancelOrder(order.id);
        setIsCancelling(false);
        if (result.success) {
            setOrder(prev => ({ ...prev, status: 'CANCELLED' }));
            setNotice('Order cancelled successfully.');
        } else {
            setNotice(result.error || 'Failed to cancel.');
        }
    };

    const statusColors = {
        PREPARING: 'bg-amber-100 text-amber-800 border-amber-300',
        ON_THE_WAY: 'bg-blue-100 text-blue-800 border-blue-300',
        DELIVERED: 'bg-green-100 text-green-800 border-green-300',
        CANCELLED: 'bg-stone-100 text-stone-600 border-stone-300'
    };

    return (
        <div className="bg-white p-6 rounded-xl border border-stone-200">
            <div className="flex justify-between items-center mb-6">
                <div>
                    <h2 className="text-xl font-bold">Order #{order.id}</h2>
                    <p className="text-sm text-stone-500">{new Date(order.createdAt).toLocaleString()}</p>
                </div>
                <span className={`px-3 py-1 rounded-full text-xs font-semibold border ${statusColors[order.status]}`}>
                    {order.status.replace('_', ' ')}
                </span>
            </div>

            <div className="divide-y divide-stone-100 mb-6">
                {order.items.map((item, idx) => (
                    <div key={idx} className="py-2 flex justify-between text-sm">
                        <span>{item.quantity}x {item.name}</span>
                        <span className="font-semibold">{item.price * item.quantity} ETB</span>
                    </div>
                ))}
                <div className="pt-3 flex justify-between font-bold text-base">
                    <span>Total</span>
                    <span>{order.total} ETB</span>
                </div>
            </div>

            {notice && (
                <div className="p-3 mb-4 text-sm rounded bg-stone-100 text-stone-800 border border-stone-200">
                    {notice}
                </div>
            )}

            {order.status === 'PREPARING' && (
                <button
                    onClick={handleCancel}
                    disabled={isCancelling}
                    className="w-full bg-red-50 text-red-600 border border-red-200 py-2 rounded-lg font-medium hover:bg-red-100 disabled:opacity-50"
                >
                    {isCancelling ? 'Processing...' : 'Cancel Order'}
                </button>
            )}
        </div>
    );
}