import Link from "next/link";
import menuData from "@/data/menu.json";
import DishList from "./DishList";
import CategoryBar from "./CategoryBar";

export default function MenuPage() {
  const dishes = menuData.data;

  return (
    <main className="p-8 max-w-4xl mx-auto">
      <h1 className="text-3xl font-bold mb-2">Our Menu</h1>
      <p className="text-gray-600 mb-6">Explore our traditional stews, grills, and beverages.</p>
      
      <CategoryBar />
      <DishList dishes={dishes} />
      
      <div className="mt-8">
        <Link href="/" className="text-blue-600 underline">&larr; Back to Home</Link>
      </div>
    </main>
  );
}