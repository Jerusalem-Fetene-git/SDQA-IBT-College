
// 4. Completing the App Tree (`app/not-found.js` & `app/menu/error.js`)

//To satisfy the robust error handling and failure path verification required for Day 40:

/* **`app/not-found.js`** (Global 404 handler)
*/
// app/not-found.js
import Link from "next/link";

export default function NotFound() {
  return (
    <div className="text-center py-20">
      <h2 className="text-3xl font-bold">Page Not Found</h2>
      <p className="text-gray-600 mt-2">Could not find the requested resource.</p>
      <Link href="/" className="mt-4 inline-block bg-orange-500 text-white px-4 py-2 rounded">
        Return Home
      </Link>
    </div>
  );
}