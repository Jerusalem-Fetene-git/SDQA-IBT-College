import Link from "next/link";
import "./globals.css";

export const metadata = {
    title: "Addis Eats | Operations & Analytics Dashboard",
    description: "Real-time orders and revenue analytics across Addis Ababa",
};

export default function RootLayout({ children }) {
    return (
        <html lang="en">
            <body className="min-h-screen bg-slate-50 text-slate-900 antialiased font-sans">
                <header className="sticky top-0 z-40 bg-white border-b border-slate-200">
                    <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 h-16 flex items-center justify-between">
                        <div className="flex items-center gap-6">
                            <Link href="/" className="flex items-center gap-2">
                                <span className="text-2xl">????</span>
                                <span className="font-bold text-xl tracking-tight text-blue-900">
                                    Addis <span className="text-amber-600">Eats</span>
                                </span>
                            </Link>
                            <nav className="hidden md:flex items-center gap-4 text-sm font-medium text-slate-600">
                                <Link href="/" className="hover:text-blue-900 transition-colors">
                                    Dashboard
                                </Link>
                                <Link href="/orders" className="hover:text-blue-900 transition-colors">
                                    Orders Table
                                </Link>
                                <Link href="/menu" className="hover:text-blue-900 transition-colors">
                                    Menu
                                </Link>
                            </nav>
                        </div>

                        <div className="flex items-center gap-3 text-xs">
                            <span className="hidden sm:inline text-slate-500 font-mono">Addis Ababa, ET</span>
                            <Link
                                href="/orders?empty=true"
                                className="px-2.5 py-1 bg-slate-100 hover:bg-slate-200 text-slate-700 rounded border border-slate-300"
                            >
                                Test Empty State
                            </Link>
                            <Link
                                href="/orders?error=true"
                                className="px-2.5 py-1 bg-rose-50 hover:bg-rose-100 text-rose-700 rounded border border-rose-200"
                            >
                                Test Error State
                            </Link>
                        </div>
                    </div>
                </header>

                {children}
            </body>
        </html>
    );
}