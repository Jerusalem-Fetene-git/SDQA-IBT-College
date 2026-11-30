// app/track/[id]/page.jsx
"use client";

import { useState, useEffect } from "react";
import MapPanel from "./MapPanel";
import { etb, when, formatRelativeTime } from "@/lib/format";
import { toCsv, downloadFile } from "@/lib/csv";

export default function TrackOrderPage({ params }) {
  const orderId = params?.id || "ADD-9021";

  // Initial seeded state (Slide 13)
  const [order, setOrder] = useState({
    id: orderId,
    status: "preparing",
    label: "Kitchen is preparing your order",
    progress: 25,
    placedAt: "2026-07-14T15:40:00.000Z",
    totalAmount: 14200, // ETB stored as integer (Slide 16)
    restaurant: 'Bole, Kitfo & Grill "Special"', // Edge cases: commas & quotes (Slide 22)
    destination: {
      address: "Cameroon St, Near Edna Mall, Bole, Addis Ababa",
      lat: 9.015,
      lng: 38.78,
    },
    courier: {
      name: "Almaz T.",
      lat: 8.9912,
      lng: 38.7845,
    },
    items: [
      { id: 1, name: "Special Kitfo with Kocho", qty: 2, price: 5400 },
      { id: 2, name: 'Doro Wat "Spicy"', qty: 1, price: 3400 },
    ],
  });

  const [connectionState, setConnectionState] = useState("connecting"); // 'live' | 'connecting' | 'closed'

  // SSE Management with strict lifecycle cleanup
  useEffect(() => {
    const es = new EventSource(`/api/orders/${order.id}/stream`);

    es.onopen = () => {
      setConnectionState("live");
    };

    es.onmessage = (event) => {
      try {
        const data = JSON.parse(event.data);
        setOrder((prev) => ({
          ...prev,
          status: data.status,
          label: data.label,
          progress: data.progress,
          courier: data.courier || prev.courier,
        }));

        // Close connection immediately when delivered
        if (data.status === "delivered") {
          setConnectionState("delivered");
          es.close();
        }
      } catch (err) {
        console.error("Malformed SSE event payload:", err);
      }
    };

    es.onerror = () => {
      setConnectionState("closed");
      es.close();
    };

    // Cleanup on unmount (Slide 13)
    return () => {
      es.close();
    };
  }, [order.id]);

  // Export Order details to RFC-compliant CSV
  const handleExportCSV = () => {
    const exportData = order.items.map((item) => ({
      "Order ID": order.id,
      Restaurant: order.restaurant,
      "Item Name": item.name,
      Quantity: item.qty,
      "Unit Price (ETB)": item.price,
      "Order Total": order.totalAmount,
      "Delivery Address": order.destination.address,
      Status: order.status,
      "Order Date": when.format(new Date(order.placedAt)),
    }));

    const csvContent = toCsv(exportData);
    downloadFile(csvContent, `AddisEats-Order-${order.id}.csv`);
  };

  return (
    <main className="min-h-screen bg-slate-50 text-slate-800 p-4 md:p-8">
      <div className="max-w-5xl mx-auto space-y-6">
        {/* Header */}
        <header className="flex flex-col sm:flex-row items-start sm:items-center justify-between pb-4 border-b border-slate-200 gap-4">
          <div>
            <div className="flex items-center gap-3">
              <h1 className="text-2xl font-bold text-slate-900">
                Order Tracking #{order.id}
              </h1>
              {/* Connection Status Badge (Slide 14) */}
              <span
                className={`inline-flex items-center gap-1.5 px-2.5 py-0.5 rounded-full text-xs font-semibold uppercase tracking-wider ${
                  connectionState === "live"
                    ? "bg-emerald-100 text-emerald-800"
                    : connectionState === "connecting"
                    ? "bg-amber-100 text-amber-800 animate-pulse"
                    : "bg-slate-200 text-slate-600"
                }`}
              >
                <span
                  className={`w-2 h-2 rounded-full ${
                    connectionState === "live"
                      ? "bg-emerald-500"
                      : connectionState === "connecting"
                      ? "bg-amber-500"
                      : "bg-slate-400"
                  }`}
                />
                {connectionState}
              </span>
            </div>
            <p className="text-sm text-slate-500 mt-1">
              Placed {when.format(new Date(order.placedAt))} (
              {formatRelativeTime(order.placedAt)})
            </p>
          </div>

          <button
            onClick={handleExportCSV}
            className="inline-flex items-center px-4 py-2 bg-indigo-600 hover:bg-indigo-700 text-white text-sm font-medium rounded-lg shadow-sm transition"
          >
            Export Order to CSV
          </button>
        </header>

        {/* Live Delivery Progress Bar */}
        <section className="bg-white p-5 rounded-xl border border-slate-200 shadow-sm">
          <div className="flex justify-between items-center mb-2">
            <span className="font-semibold text-slate-900">{order.label}</span>
            <span className="text-sm font-medium text-slate-500">
              {order.progress}%
            </span>
          </div>
          <div className="w-full bg-slate-100 rounded-full h-2.5 overflow-hidden">
            <div
              className="bg-indigo-600 h-2.5 rounded-full transition-all duration-700 ease-out"
              style={{ width: `${order.progress}%` }}
            />
          </div>
        </section>

        {/* Map & Accessible Text Layout (Slide 9) */}
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
          {/* Map Column */}
          <div className="lg:col-span-2 space-y-2">
            <MapPanel
              courier={order.courier}
              destination={order.destination}
            />
            <p className="text-xs text-slate-400">
              Blue pin indicates current courier location. Red pin indicates delivery destination.
            </p>
          </div>

          {/* Accessible Text Side-Panel */}
          <aside className="bg-white p-6 rounded-xl border border-slate-200 shadow-sm flex flex-col justify-between">
            <div className="space-y-4">
              <h2 className="text-lg font-bold text-slate-900 border-b pb-2">
                Delivery Details
              </h2>
              <div>
                <span className="text-xs font-semibold text-slate-400 uppercase">
                  Courier
                </span>
                <p className="text-slate-900 font-medium">{order.courier.name}</p>
                <p className="text-xs text-slate-500">
                  Coordinates: [{order.courier.lat.toFixed(4)},{" "}
                  {order.courier.lng.toFixed(4)}]
                </p>
              </div>

              <div>
                <span className="text-xs font-semibold text-slate-400 uppercase">
                  Delivery Address
                </span>
                <p className="text-slate-800 text-sm leading-relaxed">
                  {order.destination.address}
                </p>
              </div>

              <div>
                <span className="text-xs font-semibold text-slate-400 uppercase">
                  Restaurant
                </span>
                <p className="text-slate-800 text-sm">{order.restaurant}</p>
              </div>

              <div className="pt-2 border-t">
                <span className="text-xs font-semibold text-slate-400 uppercase">
                  Total Billed
                </span>
                <p className="text-xl font-extrabold text-slate-900">
                  {etb.format(order.totalAmount)}
                </p>
              </div>
            </div>

            <div className="mt-6 p-3 bg-slate-50 rounded-lg border border-slate-100 text-xs text-slate-500">
              All timestamps in Addis Ababa Local Time (UTC+3, EAT).
            </div>
          </aside>
        </div>
      </div>
    </main>
  );
}