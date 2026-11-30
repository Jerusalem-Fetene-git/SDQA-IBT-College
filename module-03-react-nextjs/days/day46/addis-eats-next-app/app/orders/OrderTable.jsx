import Link from "next/link";
import { formatETB, formatDate } from "@/lib/formatters";

export default function OrderTable({ orders, currentSort, currentDir }) {
  const getSortHref = (colKey) => {
    const isCurrent = currentSort === colKey;
    const nextDir = isCurrent && currentDir === "asc" ? "desc" : "asc";
    return `/orders?sort=${colKey}&dir=${nextDir}`;
  };

  const getAriaSort = (colKey) => {
    if (currentSort !== colKey) return "none";
    return currentDir === "asc" ? "ascending" : "descending";
  };

  return (
    <div className="overflow-x-auto rounded-lg border border-slate-200 bg-white shadow-sm">
      <table className="w-full text-sm text-left border-collapse">
        <caption className="p-3 text-xs text-left text-slate-500 font-medium border-b border-slate-100">
          Your orders, sorted by {currentSort} ({currentDir})
        </caption>
        <thead className="bg-slate-50 border-b border-slate-200 text-slate-700">
          <tr>
            {/* Text left-aligned */}
            <th scope="col" aria-sort={getAriaSort("id")} className="px-4 py-3 font-semibold">
              <Link href={getSortHref("id")} className="inline-flex items-center gap-1 hover:text-blue-600">
                Order ID <span>↕</span>
              </Link>
            </th>
            <th scope="col" aria-sort={getAriaSort("date")} className="px-4 py-3 font-semibold">
              <Link href={getSortHref("date")} className="inline-flex items-center gap-1 hover:text-blue-600">
                Date <span>↕</span>
              </Link>
            </th>
            <th scope="col" aria-sort={getAriaSort("area")} className="px-4 py-3 font-semibold">
              <Link href={getSortHref("area")} className="inline-flex items-center gap-1 hover:text-blue-600">
                Neighbourhood <span>↕</span>
              </Link>
            </th>
            {/* Numbers right-aligned, tabular figures */}
            <th scope="col" aria-sort={getAriaSort("items")} className="px-4 py-3 font-semibold text-right">
              <Link href={getSortHref("items")} className="inline-flex items-center gap-1 hover:text-blue-600">
                Items <span>↕</span>
              </Link>
            </th>
            <th scope="col" aria-sort={getAriaSort("total")} className="px-4 py-3 font-semibold text-right">
              <Link href={getSortHref("total")} className="inline-flex items-center gap-1 hover:text-blue-600">
                Total (ETB) <span>↕</span>
              </Link>
            </th>
          </tr>
        </thead>
        <tbody className="divide-y divide-slate-100">
          {orders.map((o) => (
            <tr key={o.id} className="hover:bg-slate-50 transition-colors">
              <td className="px-4 py-3 font-medium text-slate-900">{o.id}</td>
              <td className="px-4 py-3 text-slate-600">{formatDate(o.date)}</td>
              <td className="px-4 py-3 text-slate-600">{o.area}</td>
              <td className="px-4 py-3 text-right tabular-nums text-slate-600">{o.items}</td>
              <td className="px-4 py-3 text-right tabular-nums font-semibold text-slate-900">
                {formatETB(o.total)}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}