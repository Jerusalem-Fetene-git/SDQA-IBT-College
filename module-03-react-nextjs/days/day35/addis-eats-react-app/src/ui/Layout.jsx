import React from "react";
import { Outlet, Link } from "react-router-dom";

export function Layout({ cartCount }) {
  return (
    <div className="min-h-screen flex flex-col bg-gray-50 text-gray-800">
      <header className="bg-white shadow-sm sticky top-0 z-50">
        <div className="max-w-6xl mx-auto px-4 py-4 flex justify-between items-center">
          <Link to="/" className="text-2xl font-black text-orange-600 tracking-tight">
            Addis Eats 🇪🇹
          </Link>
          <nav className="space-x-6 font-medium">
            <Link to="/" className="hover:text-orange-600 transition">Home</Link>
            <Link to="/menu" className="hover:text-orange-600 transition">Menu</Link>
            <Link to="/cart" className="hover:text-orange-600 transition relative">
              Cart 
              {cartCount > 0 && (
                <span className="ml-1 bg-orange-600 text-white text-xs px-2 py-0.5 rounded-full">
                  {cartCount}
                </span>
              )}
            </Link>
            <Link to="/checkout" className="hover:text-orange-600 transition">Checkout</Link>
          </nav>
        </div>
      </header>

      <main className="flex-grow max-w-6xl w-full mx-auto px-4 py-8">
        <Outlet />
      </main>

      <footer className="bg-white border-t py-6 text-center text-sm text-gray-500">
        &copy; {new Date().getFullYear()} Addis Eats Frontend Application. Built for Addis Ababa.
      </footer>
    </div>
  );
}