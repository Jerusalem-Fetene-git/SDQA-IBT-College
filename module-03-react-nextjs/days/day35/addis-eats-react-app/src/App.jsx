import React, { lazy, Suspense } from "react";
import { BrowserRouter, Routes, Route, Link } from "react-router-dom";
import { AuthProvider, RequireAuth, useAuth } from "./auth/AuthContext";
import { useAuthStore } from "./auth/authStore";
import { useCartStore } from "./cart/cartStore";
import { ErrorBoundary } from "./ui/ErrorBoundary";
import { Spinner } from "./ui/Spinner";

import { Home, Menu, DishDetail } from "./menu/Menu";
import { Cart } from "./cart/Cart";
import { Login } from "./auth/Login";
import { Signup } from "./auth/Signup";

const Checkout = lazy(() => import("./checkout/Checkout").then(m => ({ default: m.Checkout })));

function NavbarNavigation() {
    const items = useCartStore((state) => state.items);
    const totalCount = items.reduce((sum, item) => sum + item.qty, 0);
    const { user } = useAuth();
    const logout = useAuthStore((state) => state.logout);

    return (
        <header className="bg-white/80 backdrop-blur-md border-b sticky top-0 z-30">
            <div className="max-w-6xl mx-auto px-6 py-4 flex justify-between items-center">
                <Link to="/" className="text-2xl font-black text-orange-600 tracking-tight">
                    Addis Eats
                </Link>
                <nav className="flex items-center space-x-6 font-semibold text-sm">
                    <Link to="/" className="hover:text-orange-600 transition">Home</Link>
                    <Link to="/menu" className="hover:text-orange-600 transition">Menu</Link>
                    <Link to="/cart" className="hover:text-orange-600 transition relative">
                        Cart
                        {totalCount > 0 && (
                            <span className="ml-1.5 bg-orange-600 text-white text-xs px-2 py-0.5 rounded-full font-bold">
                                {totalCount}
                            </span>
                        )}
                    </Link>
                    <Link to="/checkout" className="hover:text-orange-600 transition">Checkout</Link>

                    {user ? (
                        <div className="flex items-center gap-3 pl-4 border-l">
                            <span className="text-xs text-gray-500 font-medium">Hi, {user.name}</span>
                            <button
                                onClick={logout}
                                className="text-xs text-red-500 font-bold hover:underline"
                            >
                                Logout
                            </button>
                        </div>
                    ) : (
                        <div className="flex items-center gap-3 pl-4 border-l">
                            <Link to="/login" className="text-orange-600 hover:underline">Sign In</Link>
                            <Link to="/signup" className="bg-orange-600 text-white px-3.5 py-2 rounded-xl text-xs font-bold hover:bg-orange-700 transition">Sign Up</Link>
                        </div>
                    )}
                </nav>
            </div>
        </header>
    );
}

export default function App() {
    return (
        <AuthProvider>
            <BrowserRouter>
                <div className="min-h-screen flex flex-col bg-slate-50 text-gray-900 selection:bg-orange-500 selection:text-white">
                    <NavbarNavigation />
                    <main className="flex-grow max-w-6xl w-full mx-auto px-6 py-10">
                        <ErrorBoundary>
                            <Routes>
                                <Route path="/" element={<Home />} />
                                <Route path="/menu" element={<Menu />} />
                                <Route path="/menu/:id" element={<DishDetail />} />
                                <Route path="/cart" element={<Cart />} />
                                <Route path="/login" element={<Login />} />
                                <Route path="/signup" element={<Signup />} />

                                <Route
                                    path="/checkout"
                                    element={
                                        <RequireAuth>
                                            <Suspense fallback={<Spinner />}>
                                                <Checkout />
                                            </Suspense>
                                        </RequireAuth>
                                    }
                                />

                                <Route path="*" element={
                                    <div className="text-center py-24">
                                        <h2 className="text-3xl font-bold mb-2">404 - Page Not Found</h2>
                                        <p className="text-gray-500 mb-6">The link you requested is invalid.</p>
                                        <Link to="/" className="bg-orange-600 text-white px-6 py-3 rounded-xl font-semibold">Back to Home</Link>
                                    </div>
                                } />
                            </Routes>
                        </ErrorBoundary>
                    </main>
                    <footer className="bg-white border-t py-8 text-center text-xs text-gray-400">
                        &copy; {new Date().getFullYear()} Addis Eats Frontend Application.
                    </footer>
                </div>
            </BrowserRouter>
        </AuthProvider>
    );
}