import Link from 'next/link';
import { verifySession } from '../lib/auth';
import { signOutAction } from '@/app/actions/auth';

export default async function Navbar() {
    const session = await verifySession();

    return (
        <header className="border-b border-stone-200 bg-white sticky top-0 z-50">
            <div className="max-w-6xl mx-auto px-4 h-16 flex items-center justify-between">
                <Link href="/" className="font-extrabold text-2xl text-amber-700 tracking-tight">
                    Addis Eats ???
                </Link>
                <nav className="flex items-center gap-6 text-sm font-medium">
                    <Link href="/menu" className="hover:text-amber-700">Menu</Link>
                    {session ? (
                        <>
                            <Link href="/orders" className="hover:text-amber-700">My Orders</Link>
                            {session.role === 'staff' && (
                                <Link href="/kitchen" className="text-red-600 font-semibold">Kitchen Dashboard</Link>
                            )}
                            <span className="text-stone-500 font-normal">({session.name})</span>
                            <form action={signOutAction}>
                                <button type="submit" className="text-stone-600 hover:text-black">Sign Out</button>
                            </form>
                        </>
                    ) : (
                        <Link href="/signin" className="bg-amber-600 text-white px-4 py-2 rounded-lg hover:bg-amber-700">
                            Sign In
                        </Link>
                    )}
                </nav>
            </div>
        </header>
    );
}