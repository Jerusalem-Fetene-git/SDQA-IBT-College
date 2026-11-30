import { z } from "zod";

export const ADDIS_NEIGHBOURHOODS = [
  "Bole",
  "Kazanchis",
  "Megenagna",
  "Piassa",
  "Sarbet",
  "Old Airport",
];

export const orderSchema = z.object({
  name: z
    .string({ required_error: "Name is required" })
    .min(2, "Name must be at least 2 characters"),
  phone: z
    .string({ required_error: "Phone number is required" })
    .regex(
      /^(09|\+2519)\d{8}$/,
      "Phone number must start with 09… or +2519… followed by 8 digits"
    ),
  dishId: z.string().min(1, "Dish selection is required"),
  quantity: z
    .number()
    .min(1, "Quantity must be at least 1")
    .default(1),
  area: z.enum(ADDIS_NEIGHBOURHOODS, {
    errorMap: () => ({ message: "Please select a valid neighbourhood" }),
  }),
  notes: z.string().max(200, "Notes cannot exceed 200 characters").optional(),
});