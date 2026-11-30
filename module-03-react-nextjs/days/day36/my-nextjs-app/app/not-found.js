import Link from "next/link";

export default function NotFound() {
  return (
    <main className="p-8 text-center mt-20">
      <h2 className="text-4xl font-bold text-gray-800">404</h2>
      <p className="text-lg text-gray-600 mt-2">Sorry, the requested page or dish could not be found.</p>
      <Link href="/" className="mt-6 inline-block px-4 py-2 bg-amber-700 text-white rounded">
        Return Home
      </Link>
    </main>
  );
}