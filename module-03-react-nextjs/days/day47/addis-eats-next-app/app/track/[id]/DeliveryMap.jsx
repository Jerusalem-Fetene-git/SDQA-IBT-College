// app/track/[id]/DeliveryMap.jsx
"use client";

import { useEffect } from "react";
import { MapContainer, TileLayer, Marker, Popup, useMap } from "react-leaflet";
import L from "leaflet";
import "leaflet/dist/leaflet.css";

// Fix default Leaflet icon paths in bundled environments
const destinationIcon = L.divIcon({
  className: "custom-pin",
  html: `<div style="background-color: #ef4444; width: 14px; height: 14px; border-radius: 50%; border: 3px solid white; box-shadow: 0 0 6px rgba(0,0,0,0.4);"></div>`,
  iconSize: [14, 14],
  iconAnchor: [7, 7],
});

const courierIcon = L.divIcon({
  className: "custom-pin",
  html: `<div style="background-color: #2563eb; width: 18px; height: 18px; border-radius: 50%; border: 3px solid white; box-shadow: 0 0 8px rgba(37,99,235,0.6); display: flex; align-items:center; justify-content:center;">
          <div style="background-color: white; width: 6px; height: 6px; border-radius: 50%;"></div>
         </div>`,
  iconSize: [18, 18],
  iconAnchor: [9, 9],
});

// Component to dynamically fit both markers in viewport
function SetBounds({ courierPos, destinationPos }) {
  const map = useMap();

  useEffect(() => {
    if (courierPos && destinationPos) {
      const bounds = L.latLngBounds([courierPos, destinationPos]);
      map.fitBounds(bounds, { padding: [50, 50], maxZoom: 16 });
    }
  }, [courierPos, destinationPos, map]);

  return null;
}

export default function DeliveryMap({ courier, destination }) {
  const courierPos = [courier.lat, courier.lng];
  const destinationPos = [destination.lat, destination.lng];

  return (
    <div className="relative w-full h-[360px] rounded-xl overflow-hidden border border-slate-200 shadow-inner">
      <MapContainer
        center={destinationPos}
        zoom={13}
        scrollWheelZoom={false}
        style={{ height: "100%", width: "100%" }}
      >
        <TileLayer
          attribution='&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
          url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
        />

        <SetBounds courierPos={courierPos} destinationPos={destinationPos} />

        {/* Courier Pin */}
        <Marker position={courierPos} icon={courierIcon}>
          <Popup>
            <strong>Courier: {courier.name}</strong>
            <br />
            En route with your order
          </Popup>
        </Marker>

        {/* Destination Pin */}
        <Marker position={destinationPos} icon={destinationIcon}>
          <Popup>
            <strong>Delivery Location:</strong>
            <br />
            {destination.address}
          </Popup>
        </Marker>
      </MapContainer>
    </div>
  );
}