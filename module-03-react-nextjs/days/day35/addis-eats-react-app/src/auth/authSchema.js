import { z } from "zod";

const TELEBIRR_REGEX = /^(?:\+251|0)9\d{8}$/;

export const loginSchema = z.object({
    phone: z.string().regex(TELEBIRR_REGEX, "Use a valid TeleBirr number (e.g., 0911223344)"),
    pin: z.string().min(4, "PIN must be at least 4 digits"),
});

export const signupSchema = z.object({
    name: z.string().min(2, "Full name is required"),
    phone: z.string().regex(TELEBIRR_REGEX, "Use a valid TeleBirr number (e.g., 0911223344)"),
    pin: z.string().min(4, "PIN must be at least 4 digits"),
    confirmPin: z.string(),
}).refine((data) => data.pin === data.confirmPin, {
    message: "PINs do not match",
    path: ["confirmPin"],
});