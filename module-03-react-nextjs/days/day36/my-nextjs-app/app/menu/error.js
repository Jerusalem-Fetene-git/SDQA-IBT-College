"use client";

export default function Error({ error, reset }) {
  return (
    <main className="p-8 max-w-md mx-auto text-center mt-20 bg-white border rounded shadow">
      <h2 className="text-xl font-bold text-red-600">Failed to load the menu</h2>
      <p className="text-sm text-gray-600 mt-2">We encountered an issue fetching the restaurant items.</p>
      <button
        onClick={() => reset()}
        className="mt-6 px-4 py-2 bg-amber-700 text-white text-sm rounded hover:bg-amber-800"
      >
        Try again
      </button>
    </main>
  );
}