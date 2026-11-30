// app/robots.js
export default function robots() {
  return {
    rules: {
      userAgent: "*",
      allow: "/",
      disallow: ["/checkout", "/orders", "/cart", "/kitchen"],
    },
    sitemap: "https://addiseats.et/sitemap.xml",
  };
}