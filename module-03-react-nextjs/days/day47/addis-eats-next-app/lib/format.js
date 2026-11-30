// lib/format.js

/**
 * Currency Formatter for Ethiopian Birr (ETB)
 * Explicit locale and zero fraction digits for santim-less display.
 */
export const etb = new Intl.NumberFormat("en-ET", {
  style: "currency",
  currency: "ETB",
  maximumFractionDigits: 0,
});

/**
 * Absolute Date and Time Formatter
 * Explicit timezone ("Africa/Addis_Ababa", UTC+3) prevents hydration mismatches.
 */
export const when = new Intl.DateTimeFormat("en-ET", {
  dateStyle: "medium",
  timeStyle: "short",
  timeZone: "Africa/Addis_Ababa",
});

/**
 * Relative Time Formatter (e.g., "12 minutes ago", "in 5 minutes")
 */
export const relative = new Intl.RelativeTimeFormat("en", {
  numeric: "auto",
});

/**
 * Helper to compute elapsed/remaining time string from a date string or timestamp.
 */
export function formatRelativeTime(targetDate) {
  const diffInMinutes = Math.round(
    (new Date(targetDate).getTime() - Date.now()) / (1000 * 60)
  );
  if (Math.abs(diffInMinutes) < 60) {
    return relative.format(diffInMinutes, "minute");
  }
  const diffInHours = Math.round(diffInMinutes / 60);
  return relative.format(diffInHours, "hour");
}