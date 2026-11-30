import { z } from "zod";

const TELEBIRR_REGEX = /^(?:\+251|0)9\d{8}$/;

export const checkoutSchema = z.object({
    name: z.string().min(2, "Please enter your full name."),
    phone: z.string().regex(TELEBIRR_REGEX, "Use 09… or +2519… (TeleBirr format)"),
    address: z.string().min(5, "Please provide a detailed delivery address in Addis."),
    notes: z.string().optional(),
});