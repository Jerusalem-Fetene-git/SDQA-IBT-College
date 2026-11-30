// lib/schema.js

// Shared Zod Schema (lib/schema.js)
//This schema will be used by both the client-side forms
//and the
//server-side endpoints/actions to ensure data integrity
import { z } from "zod";

export const orderSchema = z.object({
    name: z.string().min(2, "Name must be at least 2 characters"),
    phone: z.string().regex(/^(09|\+2519)\d{8}$/, "Use 09… or +2519… format"),
    dishId: z.string().min(1, "Dish is required"),
    quantity: z.number().min(1, "Quantity must be at least 1"),
});