"use client";

import {
  BarChart,
  Bar,
  XAxis,
  YAxis,
  Tooltip,
  ResponsiveContainer,
  CartesianGrid,
} from "recharts";
import { formatETB } from "../../lib/formatters";

export default function RevenueChart({ data }) {
  return (
    // Slide 12: Fixed container height stops layout shift (CLS)
    <ResponsiveContainer width="100%" height={320}>
      <BarChart data={data} margin={{ top: 10, right: 20, left: 20, bottom: 20 }}>
        <CartesianGrid strokeDasharray="3 3" vertical={false} stroke="#E2E8F0" />
        <XAxis dataKey="area" stroke="#475569" tickLine={false} />
        {/* Slide 8: Bar chart axis must always start at zero */}
        <YAxis
          domain={[0, "auto"]}
          tickFormatter={(v) => formatETB(v)}
          width={90}
          stroke="#475569"
          tickLine={false}
        />
        <Tooltip
          formatter={(v) => [formatETB(v), "Revenue"]}
          cursor={{ fill: "rgba(0, 0, 0, 0.04)" }}
          contentStyle={{ borderRadius: "6px", border: "1px solid #CBD5E1" }}
        />
        <Bar dataKey="revenue" fill="#1B4D8E" radius={[4, 4, 0, 0]} name="Revenue" />
      </BarChart>
    </ResponsiveContainer>
  );
}