// app/signin/page.js
import { cookies } from "next/headers";
import { redirect } from "next/navigation";
import { createSessionToken } from "@/lib/session";

export default async function SignInPage({ searchParams }) {
  const resolvedSearchParams = await searchParams;
  let nextUrl = resolvedSearchParams?.next ?? "/";

  // Open redirect protection: Reject absolute URLs or external domains
  if (!nextUrl.startsWith("/")) {
    nextUrl = "/";
  }

  async function handleSignIn(formData) {
    "use server";
    const email = formData.get("email");
    
    // Mock user database resolution
    const mockUser = {
      id: email.includes("staff") ? "usr_staff_1" : "usr_customer_1",
      name: email.includes("staff") ? "Chef Kebede" : "Abebe Bikila",
      email,
      role: email.includes("staff") ? "staff" : "customer",
    };

    const token = await createSessionToken(mockUser);
    const cookieStore = await cookies();

    // Set secure cookie flags
    cookieStore.set("session", token, {
      httpOnly: true,
      secure: process.env.NODE_ENV === "production",
      sameSite: "lax",
      maxAge: 60 * 60 * 24 * 7, // 1 week
    });

    redirect(nextUrl);
  }

  return (
    <main className="max-w-md mx-auto py-20 px-6">
      <h1 className="text-3xl font-bold mb-6">Sign In to Addis Eats</h1>
      <form action={handleSignIn} className="space-y-4 bg-white p-6 border rounded-xl shadow-sm">
        <div>
          <label className="block text-sm font-medium">Email Address</label>
          <input
            name="email"
            type="email"
            required
            placeholder="customer@example.com (or staff@addis.com)"
            className="w-full border p-2.5 rounded-lg mt-1"
          />
        </div>
        <button
          type="submit"
          className="w-full bg-orange-600 text-white p-2.5 rounded-lg font-medium hover:bg-orange-700"
        >
          Sign In
        </button>
      </form>
    </main>
  );
}