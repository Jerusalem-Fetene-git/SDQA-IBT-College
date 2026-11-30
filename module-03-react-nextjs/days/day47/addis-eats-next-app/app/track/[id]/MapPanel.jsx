// app/track/[id]/MapPanel.jsx
"use client";

import dynamic from "next/dynamic";

const DeliveryMap = dynamic(() => import("./DeliveryMap"), {
  ssr: false, // Essential: Leaflet touches window immediately on import
  loading: () => (
    <div
      tabIndex={0}
      aria-label="Map loading placeholder"
      className="w-full h-[360px] bg-slate-100 animate-pulse rounded-xl flex items-center justify-center text-slate-400 font-medium text-sm border border-slate-200"
    >
      Loading Addis Ababa Delivery Map...
    </div>
  ),
});

export default function MapPanel(props) {
  return <DeliveryMap {...props} />;
}