// (Running the Module)
// This file uses the module to process specific orders.
 //
const { makeReceiptMaker } = require('./order.js');

// Initialize the receipt maker
// This creates a new closure with its own 'orderNo' starting at 0
const receipt = makeReceiptMaker();

// Almaz orders Doro Wat (220), Tibs (180), and Shiro (120)
console.log(receipt(220, 180, 120));
// Output: "#1: 538.20 ETB"

// Dawit orders Firfir (140) and Buna (60)
console.log(receipt(140, 60));
// Output: "#2: 207.00 ETB"