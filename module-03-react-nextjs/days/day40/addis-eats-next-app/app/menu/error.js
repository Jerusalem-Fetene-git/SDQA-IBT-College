// app/menu/error.js
"use client";

import { useEffect } from "react";

export default function Error({ error, reset }) {
  useEffect(() => {
    console.error(error);
  }, [error]);

  return (
    <div className="p-8 text-center text-red-600">
      <h2 className="text-xl font-bold">Something went wrong loading the menu!</h2>
      <button
        onClick={() => reset()}
        className="mt-4 bg-gray-800 text-white px-4 py-2 rounded text-sm"
      >
        Try again
      </button>
    </div>
  );
}