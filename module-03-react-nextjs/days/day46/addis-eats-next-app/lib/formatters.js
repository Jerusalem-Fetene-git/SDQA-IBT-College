/**
 * Formats values into Ethiopian Birr (ETB) currency.
 * Slide 13: "14200 means nothing on an axis. ETB 14,200 means something."
 */
export const formatETB = (val) => {
  return new Intl.NumberFormat("en-ET", {
    style: "currency",
    currency: "ETB",
    maximumFractionDigits: 0,
  }).format(val);
};

export const formatDate = (dateStr) => {
  return new Intl.DateTimeFormat("en-US", {
    month: "short",
    day: "numeric",
    year: "numeric",
  }).format(new Date(dateStr));
};