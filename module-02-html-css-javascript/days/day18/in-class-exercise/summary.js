// Task: Import modules and process the data pipeline using map, filter, reduce, spread, and destructuring.

// summary.js
import { orders } from './orders.js';
import { withVat, format, calculateOrderTotal } from './pricing.js';

// 1. & 2. Use map + spread to attach a 'total' field to each order
// We also use destructuring inside the map function
const ordersWithTotals = orders.map(order => ({
    ...order,
    total: calculateOrderTotal(order.items)
}));

// 3. Use filter to list only orders over 500 ETB
const highValueOrders = ordersWithTotals.filter(order => order.total > 500);

// 4. Use reduce to calculate the Grand Total of the filtered orders
const grandTotal = highValueOrders.reduce((sum, { total }) => sum + total, 0);

// 5. Print a formatted summary
console.log("--- HIGH VALUE ORDERS (> 500 ETB) ---");

highValueOrders.forEach(({ id, customer, total }) => {
    console.log(`Order #${id} for ${customer}: ${format(total)} (Incl. VAT: ${format(withVat(total))})`);
});

console.log("---------------------------------------");
console.log(`GRAND TOTAL: ${format(grandTotal)}`);