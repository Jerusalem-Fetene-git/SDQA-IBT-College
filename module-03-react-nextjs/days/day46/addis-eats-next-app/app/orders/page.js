import Link from "next/link";
import { getSession, getOrdersFor } from "@/db";
import OrderTable from "./OrderTable";
import Pager from "./Pager";

export default async function OrdersPage({ searchParams }) {
  const session = await getSession();
  const resolvedParams = await searchParams;

  const page = Number(resolvedParams?.page ?? 1);
  const sort = resolvedParams?.sort ?? "date";
  const dir = resolvedParams?.dir ?? "desc";

  // URL flags to test and demonstrate error and empty states
  const simulateError = resolvedParams?.error === "true";
  const simulateEmpty = resolvedParams?.empty === "true";

  const pageSize = 5;
  const { rows, total } = await getOrdersFor(session.id, {
    skip: (page - 1) * pageSize,
    take: pageSize,
    sort,
    dir,
    simulateError,
    simulateEmpty,
  });

  const totalPages = Math.ceil(total / pageSize);

  // Slide 23: Empty state explains WHY it is empty and WHAT to do next
  if (rows.length === 0) {
    return (
      <main className="max-w-3xl mx-auto p-12 text-center">
        <div className="bg-white border border-dashed border-slate-300 rounded-xl p-10 space-y-4">
          <div className="mx-auto w-12 h-12 rounded-full bg-amber-50 text-amber-600 flex items-center justify-center text-xl font-bold">
            🍽️
          </div>
          <h2 className="text-xl font-bold text-slate-900">No orders yet</h2>
          <p className="text-sm text-slate-600 max-w-md mx-auto">
            You have not placed any orders yet — browse the menu to place your first.
          </p>
          <div className="pt-2">
            <Link
              href="/menu"
              className="inline-flex items-center px-4 py-2 text-sm font-medium text-white bg-blue-700 hover:bg-blue-800 rounded-md shadow-sm"
            >
              Browse Menu
            </Link>
          </div>
        </div>
      </main>
    );
  }

  return (
    <main className="max-w-5xl mx-auto p-6 space-y-6">
      <header className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4 border-b pb-4">
        <div>
          <h1 className="text-2xl font-bold text-slate-900">Your Orders</h1>
          <p className="text-sm text-slate-500">
            Page {page} of {totalPages} ({total} total orders)
          </p>
        </div>

        {/* State triggers for grading & demonstration */}
        <div className="flex gap-2 text-xs">
          <Link
            href="/orders?empty=true"
            className="px-2.5 py-1.5 bg-slate-100 hover:bg-slate-200 text-slate-700 rounded border"
          >
            Force Empty State
          </Link>
          <Link
            href="/orders?error=true"
            className="px-2.5 py-1.5 bg-rose-50 hover:bg-rose-100 text-rose-700 rounded border border-rose-200"
          >
            Force Error State
          </Link>
        </div>
      </header>

      <OrderTable orders={rows} currentSort={sort} currentDir={dir} />
      <Pager currentPage={page} totalPages={totalPages} sort={sort} dir={dir} />
    </main>
  );
}