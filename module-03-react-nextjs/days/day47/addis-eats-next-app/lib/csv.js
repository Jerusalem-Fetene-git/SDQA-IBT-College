// lib/csv.js

/**
 * Escapes and serializes an array of objects into standard CSV text.
 * Values with commas, double quotes, or newlines are wrapped in double quotes.
 */
export function toCsv(rows) {
  if (!rows || !rows.length) return "";

  const cell = (v) => {
    const s = String(v ?? "");
    // If value contains quotes, commas, or newlines, escape quotes by doubling them
    return /[",\n\r]/.test(s) ? `"${s.replace(/"/g, '""')}"` : s;
  };

  const headers = Object.keys(rows[0]);
  const headerLine = headers.map(cell).join(",");

  const dataLines = rows.map((row) =>
    headers.map((key) => cell(row[key])).join(",")
  );

  return [headerLine, ...dataLines].join("\n");
}

/**
 * Triggers a browser file download using Blob and ObjectURL.
 * Immediately revokes the Object URL to avoid memory leaks.
 */
export function downloadFile(text, filename, mimeType = "text/csv;charset=utf-8") {
  const blob = new Blob([text], { type: mimeType });
  const url = URL.createObjectURL(blob);
  const anchor = document.createElement("a");

  anchor.href = url;
  anchor.download = filename;
  document.body.appendChild(anchor);
  anchor.click();

  document.body.removeChild(anchor);
  URL.revokeObjectURL(url); // Release memory allocation
}