import { getAllOrders } from "@/db";
import { formatETB } from "@/lib/formatters";
import RevenueChart from "./RevenueChart";
import OrdersOverTimeChart from "./OrdersOverTimeChart";

export default async function DashboardPage() {
  const orders = await getAllOrders();

  // Aggregate 1: Revenue by Neighbourhood (Slide 9)
  const areas = ["Bole", "Kazanchis", "Megenagna", "Piassa"];
  const revenueByArea = areas.map((area) => ({
    area,
    revenue: orders
      .filter((o) => o.area === area)
      .reduce((sum, o) => sum + o.total, 0),
  }));

  // Aggregate 2: Orders Per Day (June 2026)
  const dailyCount = orders.reduce((acc, order) => {
    acc[order.date] = (acc[order.date] || 0) + 1;
    return acc;
  }, {});

  const ordersOverTime = Object.keys(dailyCount)
    .sort()
    .map((date) => ({
      date: date.replace("2026-06-", "Jun "),
      orders: dailyCount[date],
    }));

  return (
    <main className="max-w-6xl mx-auto p-6 space-y-10">
      <header className="border-b pb-4">
        <h1 className="text-3xl font-bold tracking-tight text-slate-900">
          Addis Eats Analytics
        </h1>
        <p className="text-sm text-slate-600 mt-1">
          Aggregated performance across Addis Ababa neighbourhoods
        </p>
      </header>

      {/* Chart 1: Revenue by Area */}
      <section className="bg-white p-6 rounded-lg border border-slate-200 shadow-sm space-y-4">
        <div>
          <h2 className="text-xl font-semibold text-slate-800">Revenue by Neighbourhood</h2>
          <p className="text-xs text-slate-500">Unit: ETB · Baseline: 0 ETB</p>
        </div>

        <div className="h-80 w-full">
          <RevenueChart data={revenueByArea} />
        </div>

        {/* Slide 14: "Accessibility is a table" */}
        <details className="mt-4 border-t pt-3">
          <summary className="text-xs font-semibold text-slate-600 uppercase cursor-pointer hover:text-slate-900">
            Show accessible data table
          </summary>
          <table className="w-full mt-3 text-sm border-collapse border border-slate-200">
            <caption className="sr-only">Revenue breakdown by area in ETB</caption>
            <thead className="bg-slate-50 border-b border-slate-200 text-slate-700">
              <tr>
                <th scope="col" className="p-2 text-left font-medium">Neighbourhood</th>
                <th scope="col" className="p-2 text-right font-medium">Revenue</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100">
              {revenueByArea.map((row) => (
                <tr key={row.area}>
                  <td className="p-2 text-slate-800">{row.area}</td>
                  <td className="p-2 text-right font-mono text-slate-800">{formatETB(row.revenue)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </details>
      </section>

      {/* Chart 2: Orders Over Time */}
      <section className="bg-white p-6 rounded-lg border border-slate-200 shadow-sm space-y-4">
        <div>
          <h2 className="text-xl font-semibold text-slate-800">Orders per day, June 2026</h2>
          <p className="text-xs text-slate-500">Unit: Completed delivery orders</p>
        </div>

        <div className="h-80 w-full">
          <OrdersOverTimeChart data={ordersOverTime} />
        </div>

        {/* Accessible table fallback */}
        <details className="mt-4 border-t pt-3">
          <summary className="text-xs font-semibold text-slate-600 uppercase cursor-pointer hover:text-slate-900">
            Show accessible data table
          </summary>
          <table className="w-full mt-3 text-sm border-collapse border border-slate-200">
            <caption className="sr-only">Order volume per day in June 2026</caption>
            <thead className="bg-slate-50 border-b border-slate-200 text-slate-700">
              <tr>
                <th scope="col" className="p-2 text-left font-medium">Date</th>
                <th scope="col" className="p-2 text-right font-medium">Orders Count</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100">
              {ordersOverTime.map((row) => (
                <tr key={row.date}>
                  <td className="p-2 text-slate-800">{row.date}</td>
                  <td className="p-2 text-right font-mono text-slate-800">{row.orders}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </details>
      </section>
    </main>
  );
}