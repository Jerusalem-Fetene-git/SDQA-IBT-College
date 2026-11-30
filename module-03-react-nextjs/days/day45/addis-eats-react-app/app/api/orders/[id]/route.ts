import { NextResponse } from 'next/server';
import { verifySession } from '@/lib/auth';
import { ORDERS } from '@/lib/db';

export async function GET(request: Request, context: { params: Promise<{ id: string }> }) {
    const { id } = await context.params;
    const session = await verifySession();

    if (!session) {
        return NextResponse.json({ error: 'Unauthorized' }, { status: 401 });
    }

    const order = ORDERS.find(o => o.id === id);
    if (!order) {
        return NextResponse.json({ error: 'Not Found' }, { status: 404 });
    }

    // Scoped to session owner or staff
    if (order.userId !== session.userId && session.role !== 'staff') {
        return NextResponse.json({ error: 'Forbidden' }, { status: 403 });
    }

    return NextResponse.json(order);
}