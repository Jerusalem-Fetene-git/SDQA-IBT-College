// app/sitemap.js
import { db } from "@/lib/db";

export default async function sitemap() {
  const baseUrl = "https://addiseats.et";
  const dishes = await db.dish.findMany();

  const dishUrls = dishes.map((dish) => ({
    url: `${baseUrl}/menu/${dish.id}`,
    lastModified: new Date(),
    priority: 0.8,
  }));

  return [
    {
      url: baseUrl,
      lastModified: new Date(),
      priority: 1.0,
    },
    {
      url: `${baseUrl}/menu`,
      lastModified: new Date(),
      priority: 0.9,
    },
    ...dishUrls,
  ];
}