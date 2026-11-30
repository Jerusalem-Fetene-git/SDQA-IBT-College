import Link from "next/link";

export default function Pager({ currentPage, totalPages, sort, dir }) {
  if (totalPages <= 1) return null;

  const makeHref = (p) => `/orders?page=${p}&sort=${sort}&dir=${dir}`;

  return (
    <nav aria-label="Pagination" className="flex items-center justify-between pt-4">
      <div className="flex gap-2">
        {currentPage > 1 ? (
          <Link
            href={makeHref(currentPage - 1)}
            className="px-3 py-1.5 text-sm font-medium border border-slate-300 rounded bg-white hover:bg-slate-50 text-slate-700"
          >
            ← Previous
          </Link>
        ) : (
          <span className="px-3 py-1.5 text-sm font-medium border border-slate-200 rounded bg-slate-50 text-slate-400 cursor-not-allowed">
            ← Previous
          </span>
        )}

        {currentPage < totalPages ? (
          <Link
            href={makeHref(currentPage + 1)}
            className="px-3 py-1.5 text-sm font-medium border border-slate-300 rounded bg-white hover:bg-slate-50 text-slate-700"
          >
            Next →
          </Link>
        ) : (
          <span className="px-3 py-1.5 text-sm font-medium border border-slate-200 rounded bg-slate-50 text-slate-400 cursor-not-allowed">
            Next →
          </span>
        )}
      </div>

      <div className="flex gap-1">
        {Array.from({ length: totalPages }, (_, i) => i + 1).map((p) => {
          const isActive = p === currentPage;
          return (
            <Link
              key={p}
              href={makeHref(p)}
              aria-current={isActive ? "page" : undefined}
              className={`px-3 py-1 text-sm font-medium rounded ${
                isActive
                  ? "bg-blue-700 text-white"
                  : "bg-white text-slate-700 border border-slate-200 hover:bg-slate-50"
              }`}
            >
              {p}
            </Link>
          );
        })}
      </div>
    </nav>
  );
}