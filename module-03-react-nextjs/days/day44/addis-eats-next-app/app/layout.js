// app/layout.js
import { Inter } from "next/font/google";
import "./globals.css";

const inter = Inter({ subsets: ["latin"], display: "swap" });

export const metadata = {
  metadataBase: new URL("https://addiseats.et"),
  title: {
    template: "%s · Addis Eats",
    default: "Addis Eats — Authentic Ethiopian Food Delivery in Addis Ababa",
  },
  description: "Order Doro Wat, Tibs, Kitfo and Shiro from kitchens in Bole and Kazanchis, delivered across Addis Ababa.",
  openGraph: {
    title: "Addis Eats — Food Delivery in Addis Ababa",
    description: "Traditional Ethiopian cuisine delivered fresh to your door.",
    url: "https://addiseats.et",
    siteName: "Addis Eats",
    locale: "en_ET",
    type: "website",
  },
};

export default function RootLayout({ children }) {
  return (
    <html lang="en" className={inter.className}>
      <body className="bg-gray-50 text-gray-900 antialiased min-h-screen">
        {children}
      </body>
    </html>
  );
}