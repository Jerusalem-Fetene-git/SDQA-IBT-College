export default function CategoryBar() {
  return (
    <div className="flex gap-2 overflow-x-auto pb-2 mb-6">
      {["All", "Traditional Stews", "Tibs & Grills", "Kitfo", "Vegan / Tsom", "Beverages"].map((cat) => (
        <span key={cat} className="px-3 py-1 bg-gray-100 border rounded-full text-sm text-gray-700 whitespace-nowrap">
          {cat}
        </span>
      ))}
    </div>
  );
}