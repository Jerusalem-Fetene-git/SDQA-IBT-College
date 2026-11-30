import { signInAction } from '@/app/actions/auth';

function sanitizeRedirect(url: string | undefined): string {
    if (!url) return '/';
    // Attack 3 Defense: strictly enforce internal root-relative URLs
    if (url.startsWith('/') && !url.startsWith('//') && !url.includes('\\')) {
        return url;
    }
    return '/';
}

export default async function SignInPage({
    searchParams
}: {
    searchParams: Promise<{ next?: string }>;
}) {
    const { next } = await searchParams;
    const safeNext = sanitizeRedirect(next);

    return (
        <div className="max-w-md mx-auto mt-16 bg-white p-8 border border-stone-200 rounded-xl shadow-sm">
            <h1 className="text-2xl font-bold mb-2">Sign In</h1>
            <p className="text-sm text-stone-500 mb-6">Choose an identity to inspect authentication & authorization.</p>

            <form action={signInAction} className="space-y-4">
                <input type="hidden" name="next" value={safeNext} />
                <div>
                    <label className="block text-sm font-medium mb-1">Select Persona</label>
                    <select name="email" className="w-full border p-2 rounded-lg bg-stone-50">
                        <option value="abebe@addiseats.com">Customer: Abebe Bikila (cust_1)</option>
                        <option value="chef@addiseats.com">Staff: Chef Almaz (staff_1)</option>
                    </select>
                </div>
                <button type="submit" className="w-full bg-amber-600 text-white py-2 rounded-lg font-medium hover:bg-amber-700">
                    Sign In
                </button>
            </form>
        </div>
    );
}