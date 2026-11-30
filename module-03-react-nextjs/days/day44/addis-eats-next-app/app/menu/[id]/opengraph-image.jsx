// app/menu/[id]/opengraph-image.jsx
import { ImageResponse } from "next/og";
import { getDish } from "@/lib/db";

export const size = { width: 1200, height: 630 };
export const contentType = "image/png";

export default async function Image({ params }) {
  const { id } = await params;
  const dish = await getDish(id);

  const name = dish ? dish.name : "Addis Eats Menu";
  const price = dish ? `${dish.price} ETB` : "Fresh & Traditional";

  return new ImageResponse(
    (
      <div
        style={{
          fontSize: 60,
          background: "#1c1917",
          color: "white",
          width: "100%",
          height: "100%",
          display: "flex",
          flexDirection: "column",
          justifyContent: "center",
          padding: "80px",
        }}
      >
        <div style={{ color: "#f97316", fontSize: 24, marginBottom: 16, textTransform: "uppercase" }}>
          Addis Eats
        </div>
        <div style={{ fontWeight: "bold", lineHeight: 1.2 }}>{name}</div>
        <div style={{ fontSize: 36, color: "#4ade80", marginTop: 20 }}>{price}</div>
      </div>
    ),
    { ...size }
  );
}