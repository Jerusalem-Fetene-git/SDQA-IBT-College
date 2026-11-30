import "./globals.css";
import { Providers } from "./providers";

export const metadata = {
  title: "Addis Eats",
  description: "Authentic Ethiopian Highland Cuisine",
};

export default function RootLayout({ children }) {
  return (
    <html lang="en">
      <body className="min-h-screen flex flex-col bg-gray-50 text-gray-900">
        <header className="bg-amber-800 text-white p-4 shadow-md flex justify-between items-center">
          <h1 className="text-xl font-bold tracking-wide">Addis Eats 🇪🇹</h1>
          <nav className="space-x-4 text-sm">
            <a href="/" className="hover:underline">Home</a>
            <a href="/menu" className="hover:underline">Menu</a>
            <a href="/cart" className="hover:underline">Cart</a>
            <a href="/checkout" className="hover:underline">Checkout</a>
          </nav>
        </header>

        <div className="flex-1">
          <Providers>{children}</Providers>
        </div>

        <footer className="bg-gray-900 text-white p-4 text-center text-xs">
          &copy; {new Date().getFullYear()} Addis Eats Restaurant Group. All rights reserved.
        </footer>
      </body>
    </html>
  );
}