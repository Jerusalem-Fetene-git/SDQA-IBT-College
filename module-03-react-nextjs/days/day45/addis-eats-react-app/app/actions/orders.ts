'use server';

import { verifySession } from '@/lib/auth';
import { ORDERS } from '@/lib/db';
import { revalidatePath } from 'next/cache';

export async function cancelOrder(orderId: string) {
    // LAYER 3 (A): Check session validity on server action
    const session = await verifySession();
    if (!session) {
        return { success: false, error: '401: Unauthorized. Please sign in.' };
    }

    // LAYER 3 (B): Find order and verify ownership
    const order = ORDERS.find(o => o.id === orderId);
    if (!order) {
        return { success: false, error: '404: Order not found.' };
    }

    // Attack 2 check: Scoped verification against session.userId
    if (order.userId !== session.userId && session.role !== 'staff') {
        return { success: false, error: '403: Forbidden. You do not own this order.' };
    }

    order.status = 'CANCELLED';
    revalidatePath('/orders');
    revalidatePath(`/orders/${orderId}`);

    return { success: true, message: `Order ${orderId} has been successfully cancelled.` };
}

export async function updateOrderStatus(orderId: string, status: 'PREPARING' | 'ON_THE_WAY' | 'DELIVERED') {
    // Layer 3 role-based check
    const session = await verifySession();
    if (!session || session.role !== 'staff') {
        return { success: false, error: '403: Forbidden. Staff role required.' };
    }

    const order = ORDERS.find(o => o.id === orderId);
    if (!order) return { success: false, error: 'Order not found.' };

    order.status = status;
    revalidatePath('/kitchen');
    revalidatePath(`/orders/${orderId}`);
    return { success: true };
}