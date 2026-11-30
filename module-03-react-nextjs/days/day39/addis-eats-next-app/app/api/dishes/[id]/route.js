// app/api/dishes/[id]/route.js
import { getDish } from "@/lib/db";

export async function GET(request, { params }) {
  const { id } = await params;
  const dish = await getDish(id);

  if (!dish) {
    return Response.json(
      { error: "No such thing", message: `Dish ${id} does not exist.` },
      { status: 404 }
    );
  }

  return Response.json(dish, { status: 200 });
}