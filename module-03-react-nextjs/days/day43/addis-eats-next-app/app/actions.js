// app/actions.js
"use server";

import { orderSchema } from "./schema.js";
import { createOrder, getSession } from "./db.js";
import { revalidatePath } from "next/cache";

export async function handlePlaceOrder(prevState, formData) {
  const session = await getSession();

  const rawData = {
    name: formData.get("name"),
    phone: formData.get("phone"),
    dishId: formData.get("dishId"),
    quantity: formData.get("quantity"),
    notes: formData.get("notes"),
  };

  const parsed = orderSchema.safeParse(rawData);

  if (!parsed.success) {
    return {
      success: false,
      fieldErrors: parsed.error.flatten().fieldErrors,
    };
  }

  try {
    const order = await createOrder({
      ...parsed.data,
      userId: session.id,
    });

    revalidatePath("/orders");
    return { success: true, orderId: order.id };
  } catch (err) {
    return { success: false, error: "Failed to place order." };
  }
}