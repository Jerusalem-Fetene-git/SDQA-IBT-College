// app/actions.js
"use server";

import { orderSchema } from "@/lib/schema";
import { createOrder, getOrder, markCancelled, getSession } from "@/lib/db";
import { revalidatePath } from "next/cache";

export async function placeOrder(prevState, formData) {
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
    const order = await createOrder(parsed.data);
    revalidatePath("/orders");
    return { success: true, orderId: order.id };
  } catch (err) {
    return { success: false, error: "Failed to create order." };
  }
}

export async function cancelOrder(orderId) {
  const user = await getSession();
  if (!user) throw new Error("Not signed in");

  const order = await getOrder(orderId);
  if (!order) throw new Error("Order not found");

  // Crucial check: Ensuring the signed-in user owns the record
  if (order.userId !== user.id) {
    throw new Error("Unauthorized: You cannot cancel another user's order.");
  }

  await markCancelled(orderId);
  revalidatePath("/orders");
}