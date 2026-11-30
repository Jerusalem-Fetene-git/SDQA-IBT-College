// app/layout.jsx
import "./globals.css";

const siteUrl = process.env.NEXT_PUBLIC_SITE_URL || "https://addis-eats.vercel.app";

export const metadata = {
  metadataBase: new URL(siteUrl),
  title: "Addis Eats | Fast Addis Ababa Food Delivery",
  description: "Authentic Ethiopian food delivered to your door in Bole, Kazanchis, and Yeka.",
  openGraph: {
    title: "Addis Eats",
    description: "Order fresh Kitfo, Doro Wat, and Tibs live.",
    url: siteUrl,
    siteName: "Addis Eats",
    locale: "en_ET",
    type: "website",
  },
};

export default function RootLayout({ children }) {
  return (
    <html lang="en">
      <body className="antialiased bg-slate-50 text-slate-900">{children}</body>
    </html>
  );
}