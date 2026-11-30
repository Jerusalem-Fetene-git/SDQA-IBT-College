import Link from 'next/link';

export default function HomePage() {
    return (
        <div className="flex flex-col items-center justify-center text-center py-20">
            <h1 className="text-5xl font-extrabold text-stone-900 tracking-tight sm:text-6xl">
                Authentic Taste of <span className="text-amber-700">Addis Ababa</span>
            </h1>
            <p className="mt-4 max-w-2xl text-lg text-stone-600">
                From sizzling clay pot Tibs to rich Doro Wat, order authentic homemade Ethiopian delicacies
                prepared with authentic teff injera.
            </p>
            <div className="mt-8 flex gap-4">
                <Link href="/menu" className="bg-amber-600 text-white px-6 py-3 rounded-lg font-semibold hover:bg-amber-700">
                    Browse the Menu
                </Link>
                <Link href="/orders" className="border border-stone-300 px-6 py-3 rounded-lg font-semibold hover:bg-stone-100">
                    Track Your Order
                </Link>
            </div>
        </div>
    );
}