import FilterShell from "./FilterShell";
import DishList from "./DishList";

export const revalidate = 3600; // ISR window

async function getDishes() {
  try {
    const res = await fetch("https://addis-eats-backend.onrender.com/menu", {
      next: { revalidate: 3600 },
    });
    if (!res.ok) throw new Error("Failed to fetch menu");
    const data = await res.json();
    return data.data || [];
  } catch (error) {
    console.error(error);
    return [];
  }
}

export default async function MenuPage() {
  const dishes = await getDishes(); // Data fetched straight on the server

  return (
    <FilterShell>
      {/* Passed as children: stays pure server-rendered markup, ships zero JavaScript */}
      <DishList dishes={dishes} />
    </FilterShell>
  );
}