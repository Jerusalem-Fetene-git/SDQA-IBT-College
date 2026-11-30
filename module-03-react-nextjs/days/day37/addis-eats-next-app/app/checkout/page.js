import { cookies } from "next/headers";

// Force dynamic rendering on every request
export const dynamic = "force-dynamic";
// Explanation: Reading cookies() below requires runtime server evaluation 
// because user security tokens change dynamically per individual request.

export default function CheckoutPage() {
  const cookieStore = cookies();
  const userSession = cookieStore.get("session")?.value;

  return (
    <main className="p-8 max-w-2xl mx-auto">
      <h1 className="text-3xl font-bold mb-4">Secure Checkout</h1>
      {userSession ? (
        <p className="text-green-700">Active session verified. Processing order context...</p>
      ) : (
        <p className="text-amber-700">Authentication required. Please sign in to access secure checkout.</p>
      )}
    </main>
  );
}