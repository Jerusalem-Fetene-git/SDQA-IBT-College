"use client";

import {
  LineChart,
  Line,
  XAxis,
  YAxis,
  Tooltip,
  ResponsiveContainer,
  CartesianGrid,
} from "recharts";

export default function OrdersOverTimeChart({ data }) {
  return (
    <ResponsiveContainer width="100%" height={320}>
      <LineChart data={data} margin={{ top: 10, right: 20, left: 20, bottom: 20 }}>
        <CartesianGrid strokeDasharray="3 3" vertical={false} stroke="#E2E8F0" />
        <XAxis dataKey="date" stroke="#475569" tickLine={false} />
        <YAxis allowDecimals={false} stroke="#475569" tickLine={false} width={40} />
        <Tooltip
          formatter={(v) => [`${v} orders`, "Orders"]}
          contentStyle={{ borderRadius: "6px", border: "1px solid #CBD5E1" }}
        />
        <Line
          type="monotone"
          dataKey="orders"
          stroke="#0D9488"
          strokeWidth={3}
          dot={{ r: 4, fill: "#0D9488" }}
          activeDot={{ r: 6 }}
          name="Orders"
        />
      </LineChart>
    </ResponsiveContainer>
  );
}