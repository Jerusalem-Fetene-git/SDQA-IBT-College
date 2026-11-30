import Link from "next/link";
// In app/page.tsx:
import { getAllOrders } from "../db";
//import { getAllOrders } from "lib/db";
import { formatETB, formatDate } from "@/lib/formatters";
import RevenueChart from "./dashboard/RevenueChart";
import OrdersOverTimeChart from "./dashboard/OrdersOverTimeChart";

// Define TypeScript interfaces
interface Order {
    id: string;
    userId?: string;
    dishId?: string;
    area: string;
    total: number;
    date: string;
    status: string;
    items: number;
    name?: string;
    phone?: string;
}

interface AreaSummary {
    area: string;
    revenue: number;
    orderCount: number;
}

interface DailySummary {
    dateKey: string;
    dateFormatted: string;
    orders: number;
}

export default async function FrontDashboardPage() {
    const orders: Order[] = await getAllOrders();

    // 1. Server-side calculations (Slide 9: Aggregate before it crosses)
    const totalRevenue = orders.reduce((sum, o) => sum + o.total, 0);
    const totalOrders = orders.length;
    const averageOrderValue = totalOrders > 0 ? Math.round(totalRevenue / totalOrders) : 0;

    // Neighbourhood revenue aggregation
    const targetAreas = ["Bole", "Kazanchis", "Megenagna", "Piassa"];
    const revenueByArea: AreaSummary[] = targetAreas.map((area) => {
        const areaOrders = orders.filter((o) => o.area === area);
        const revenue = areaOrders.reduce((sum, o) => sum + o.total, 0);
        return {
            area,
            revenue,
            orderCount: areaOrders.length,
        };
    });

    // Top revenue area
    const topNeighbourhood = [...revenueByArea].sort((a, b) => b.revenue - a.revenue)[0] || {
        area: "N/A",
        revenue: 0,
        orderCount: 0,
    };

    // Daily order count for June 2026
    const dailyDistribution = orders.reduce<Record<string, number>>((acc, order) => {
        acc[order.date] = (acc[order.date] || 0) + 1;
        return acc;
    }, {});

    const ordersOverTime: DailySummary[] = Object.keys(dailyDistribution)
        .sort()
        .map((date) => ({
            dateKey: date,
            dateFormatted: date.replace("2026-06-", "Jun "),
            orders: dailyDistribution[date],
        }));

    // 5 Most recent orders for preview
    const recentOrders = [...orders]
        .sort((a, b) => new Date(b.date).getTime() - new Date(a.date).getTime())
        .slice(0, 5);

    return (
        <main className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8 space-y-8">
            {/* Header */}
            <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4 border-b border-slate-200 pb-5">
                <div>
                    <h1 className="text-3xl font-extrabold tracking-tight text-slate-900">
                        Operations &amp; Revenue Dashboard
                    </h1>
                    <p className="text-sm text-slate-600 mt-1">
                        Performance overview for Addis Ababa delivery hubs | June 2026
                    </p>
                </div>
                <div className="flex items-center gap-2">
                    <Link
                        href="/orders"
                        className="inline-flex items-center px-4 py-2 text-sm font-semibold text-white bg-blue-700 hover:bg-blue-800 rounded-lg shadow-sm transition-colors"
                    >
                        Open Full Orders Table &rarr;
                    </Link>
                </div>
            </div>

            {/* KPI Cards */}
            <section aria-label="Key Performance Indicators" className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-5">
                <div className="bg-white p-5 rounded-xl border border-slate-200 shadow-sm">
                    <p className="text-xs uppercase font-semibold tracking-wider text-slate-500">Total Revenue</p>
                    <p className="text-2xl font-bold font-mono text-slate-900 mt-2">{formatETB(totalRevenue)}</p>
                    <span className="inline-block mt-2 text-xs text-emerald-700 bg-emerald-50 px-2 py-0.5 rounded font-medium">
                        June 2026 To Date
                    </span>
                </div>

                <div className="bg-white p-5 rounded-xl border border-slate-200 shadow-sm">
                    <p className="text-xs uppercase font-semibold tracking-wider text-slate-500">Orders Fulfilled</p>
                    <p className="text-2xl font-bold font-mono text-slate-900 mt-2">{totalOrders}</p>
                    <span className="inline-block mt-2 text-xs text-blue-700 bg-blue-50 px-2 py-0.5 rounded font-medium">
                        Across 4 Hubs
                    </span>
                </div>

                <div className="bg-white p-5 rounded-xl border border-slate-200 shadow-sm">
                    <p className="text-xs uppercase font-semibold tracking-wider text-slate-500">Average Order Value</p>
                    <p className="text-2xl font-bold font-mono text-slate-900 mt-2">{formatETB(averageOrderValue)}</p>
                    <span className="inline-block mt-2 text-xs text-slate-600 bg-slate-100 px-2 py-0.5 rounded font-medium">
                        Per transaction
                    </span>
                </div>

                <div className="bg-white p-5 rounded-xl border border-slate-200 shadow-sm">
                    <p className="text-xs uppercase font-semibold tracking-wider text-slate-500">Top Neighbourhood</p>
                    <p className="text-2xl font-bold text-slate-900 mt-2">{topNeighbourhood.area}</p>
                    <p className="text-xs text-slate-500 mt-1 font-mono">{formatETB(topNeighbourhood.revenue)} gross</p>
                </div>
            </section>

            {/* Dual Charts Grid */}
            <div className="grid grid-cols-1 lg:grid-cols-2 gap-8">
                {/* Chart 1: Bar Chart */}
                <section className="bg-white p-6 rounded-xl border border-slate-200 shadow-sm flex flex-col justify-between">
                    <div>
                        <div className="flex items-baseline justify-between">
                            <h2 className="text-lg font-bold text-slate-900">Revenue by Neighbourhood</h2>
                            <span className="text-xs font-mono font-medium text-slate-500">Unit: ETB</span>
                        </div>
                        <p className="text-xs text-slate-500 mt-0.5">
                            Comparative gross receipts across active delivery sectors (Axis starts at 0).
                        </p>

                        <div className="h-80 w-full mt-4">
                            <RevenueChart data={revenueByArea} />
                        </div>
                    </div>

                    {/* Accessible Table */}
                    <div className="mt-4 pt-3 border-t border-slate-100">
                        <details className="group">
                            <summary className="text-xs font-semibold text-slate-500 uppercase tracking-wide cursor-pointer hover:text-slate-800">
                                View data as accessible table
                            </summary>
                            <div className="mt-3 overflow-x-auto">
                                <table className="w-full text-xs text-left border-collapse border border-slate-200">
                                    <caption className="sr-only">Revenue by Addis Ababa neighbourhood</caption>
                                    <thead className="bg-slate-50 border-b border-slate-200 text-slate-700">
                                        <tr>
                                            <th scope="col" className="p-2 font-semibold">Neighbourhood</th>
                                            <th scope="col" className="p-2 font-semibold text-right">Orders</th>
                                            <th scope="col" className="p-2 font-semibold text-right">Revenue (ETB)</th>
                                        </tr>
                                    </thead>
                                    <tbody className="divide-y divide-slate-100">
                                        {revenueByArea.map((row) => (
                                            <tr key={row.area}>
                                                <td className="p-2 text-slate-800 font-medium">{row.area}</td>
                                                <td className="p-2 text-right font-mono text-slate-600">{row.orderCount}</td>
                                                <td className="p-2 text-right font-mono font-semibold text-slate-900">{formatETB(row.revenue)}</td>
                                            </tr>
                                        ))}
                                    </tbody>
                                </table>
                            </div>
                        </details>
                    </div>
                </section>

                {/* Chart 2: Line Chart */}
                <section className="bg-white p-6 rounded-xl border border-slate-200 shadow-sm flex flex-col justify-between">
                    <div>
                        <div className="flex items-baseline justify-between">
                            <h2 className="text-lg font-bold text-slate-900">Orders per day, June 2026</h2>
                            <span className="text-xs font-mono font-medium text-slate-500">Unit: Completed orders</span>
                        </div>
                        <p className="text-xs text-slate-500 mt-0.5">
                            Daily customer order velocity throughout the current operational cycle.
                        </p>

                        <div className="h-80 w-full mt-4">
                            <OrdersOverTimeChart
                                data={ordersOverTime.map((d) => ({
                                    date: d.dateFormatted,
                                    orders: d.orders,
                                }))}
                            />
                        </div>
                    </div>

                    {/* Accessible Table */}
                    <div className="mt-4 pt-3 border-t border-slate-100">
                        <details className="group">
                            <summary className="text-xs font-semibold text-slate-500 uppercase tracking-wide cursor-pointer hover:text-slate-800">
                                View data as accessible table
                            </summary>
                            <div className="mt-3 overflow-x-auto">
                                <table className="w-full text-xs text-left border-collapse border border-slate-200">
                                    <caption className="sr-only">Daily order counts for June 2026</caption>
                                    <thead className="bg-slate-50 border-b border-slate-200 text-slate-700">
                                        <tr>
                                            <th scope="col" className="p-2 font-semibold">Date</th>
                                            <th scope="col" className="p-2 font-semibold text-right">Orders Delivered</th>
                                        </tr>
                                    </thead>
                                    <tbody className="divide-y divide-slate-100">
                                        {ordersOverTime.map((row) => (
                                            <tr key={row.dateKey}>
                                                <td className="p-2 text-slate-800 font-medium">{row.dateFormatted}</td>
                                                <td className="p-2 text-right font-mono font-semibold text-slate-900">{row.orders}</td>
                                            </tr>
                                        ))}
                                    </tbody>
                                </table>
                            </div>
                        </details>
                    </div>
                </section>
            </div>

            {/* Recent Orders Preview */}
            <section className="bg-white rounded-xl border border-slate-200 shadow-sm p-6 space-y-4">
                <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-2 border-b border-slate-100 pb-3">
                    <div>
                        <h2 className="text-lg font-bold text-slate-900">Recent Customer Orders</h2>
                        <p className="text-xs text-slate-500">
                            Latest 5 incoming orders. Check details or view the full table to sort and page.
                        </p>
                    </div>
                    <Link
                        href="/orders?page=1&amp;sort=date&amp;dir=desc"
                        className="text-sm font-semibold text-blue-700 hover:text-blue-900 hover:underline"
                    >
                        View all orders &rarr;
                    </Link>
                </div>

                <div className="overflow-x-auto">
                    <table className="w-full text-sm text-left border-collapse">
                        <caption className="sr-only">Recent completed orders in Addis Ababa</caption>
                        <thead className="bg-slate-50 text-slate-700 border-b border-slate-200">
                            <tr>
                                <th scope="col" className="px-4 py-2.5 font-semibold">Order ID</th>
                                <th scope="col" className="px-4 py-2.5 font-semibold">Date</th>
                                <th scope="col" className="px-4 py-2.5 font-semibold">Neighbourhood</th>
                                <th scope="col" className="px-4 py-2.5 font-semibold text-right">Items</th>
                                <th scope="col" className="px-4 py-2.5 font-semibold text-right">Total (ETB)</th>
                                <th scope="col" className="px-4 py-2.5 font-semibold text-center">Status</th>
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-slate-100">
                            {recentOrders.map((o) => (
                                <tr key={o.id} className="hover:bg-slate-50 transition-colors">
                                    <td className="px-4 py-3 font-medium text-slate-900">{o.id}</td>
                                    <td className="px-4 py-3 text-slate-600">{formatDate(o.date)}</td>
                                    <td className="px-4 py-3 text-slate-600">{o.area}</td>
                                    <td className="px-4 py-3 text-right font-mono tabular-nums text-slate-600">{o.items}</td>
                                    <td className="px-4 py-3 text-right font-mono tabular-nums font-semibold text-slate-900">
                                        {formatETB(o.total)}
                                    </td>
                                    <td className="px-4 py-3 text-center">
                                        <span className="inline-flex items-center px-2 py-0.5 rounded-full text-xs font-medium bg-emerald-100 text-emerald-800">
                                            {o.status}
                                        </span>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                </div>
            </section>
        </main>
    );
}