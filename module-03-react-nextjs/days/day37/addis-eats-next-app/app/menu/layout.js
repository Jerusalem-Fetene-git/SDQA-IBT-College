import Link from "next/link";

export default function MenuLayout({ children }) {
  return (
    <div className="flex min-h-[calc(100vh-8rem)]">
      {/* Persistent Sidebar across /menu sub-navigation */}
      <aside className="w-64 bg-white border-r p-6 hidden md:block shadow-sm">
        <h3 className="font-bold text-gray-800 uppercase tracking-wider text-xs mb-4">Categories</h3>
        <ul className="space-y-3 text-sm text-amber-800 font-medium">
          <li><Link href="/menu" className="hover:underline block">🍽️ All Offerings</Link></li>
          <li><Link href="/menu" className="hover:underline block">🍲 Traditional Stews & Wat</Link></li>
          <li><Link href="/menu" className="hover:underline block">🔥 Tibs & Grills</Link></li>
          <li><Link href="/menu" className="hover:underline block">🥩 Raw & Cured Kitfo</Link></li>
          <li><Link href="/menu" className="hover:underline block">🌱 Fasting & Vegan Tsom</Link></li>
          <li><Link href="/menu" className="hover:underline block">🍯 Beverages & Tej</Link></li>
        </ul>
      </aside>

      {/* Dynamic Segment Slot */}
      <main className="flex-1 p-8 bg-gray-50">{children}</main>
    </div>
  );
}