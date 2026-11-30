// lib/session.js
import { cookies } from "next/headers";

// Simple mock token signer/verifier for project training purposes
export async function createSessionToken(user) {
  return Buffer.from(JSON.stringify(user)).toString("base64");
}

export async function getSession() {
  const cookieStore = await cookies();
  const token = cookieStore.get("session")?.value;
  if (!token) return null;

  try {
    const user = JSON.parse(Buffer.from(token, "base64").toString("utf-8"));
    return user; // Returns { id, name, email, role }
  } catch {
    return null;
  }
}