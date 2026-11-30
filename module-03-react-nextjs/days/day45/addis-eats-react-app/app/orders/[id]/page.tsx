import { notFound, redirect } from 'next/navigation';
import { verifySession } from '@/lib/auth';
import { ORDERS } from '@/lib/db';
import PolledOrderStatus from '@/components/PolledOrderStatus';

export default async function OrderDetailPage({ params }: { params: Promise<{ id: string }> }) {
    const { id } = await params;

    // Layer 2 Check
    const session = await verifySession();
    if (!session) redirect(`/signin?next=/orders/${id}`);

    // Layer 3 Check: Query verified strictly against ownership
    const order = ORDERS.find(o => o.id === id);
    if (!order) notFound();

    if (order.userId !== session.userId && session.role !== 'staff') {
        redirect('/orders'); // Disallow viewing orders belonging to another customer
    }

    return (
        <div className="max-w-lg mx-auto py-8">
            {/* Pre-seeded data passed directly: zero spinners on arrival */}
            <PolledOrderStatus initialOrder={order} />
        </div>
    );
}