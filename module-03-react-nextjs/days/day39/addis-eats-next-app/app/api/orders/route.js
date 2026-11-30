// app/api/orders/route.js
import { orderSchema } from "@/lib/schema";
import { createOrder } from "@/lib/db";

export async function POST(request) {
  try {
    const body = await request.json();
    const result = orderSchema.safeParse(body);

    if (!result.success) {
      return Response.json(
        {
          error: "Validation failed",
          fieldErrors: result.error.flatten().fieldErrors,
        },
        { status: 422 }
      );
    }

    const order = await createOrder(result.data);
    return Response.json(order, { status: 201 });
  } catch (err) {
    return Response.json({ error: "Server error", message: err.message }, { status: 500 });
  }
}