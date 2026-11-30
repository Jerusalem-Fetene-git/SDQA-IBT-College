// Task: Export calculation and formatting functions.
// pricing.js
export const VAT = 0.15;

// Adds VAT to a price
export const withVat = (n) => n * (1 + VAT);

// Formats a number to the "0.00 ETB" string format
export const format = (n) => `${n.toFixed(2)} ETB`;

// Helper to calculate total for an array of items (using destructuring)
export const calculateOrderTotal = (items) =>
    items.reduce((sum, { price, qty }) => sum + price * qty, 0);