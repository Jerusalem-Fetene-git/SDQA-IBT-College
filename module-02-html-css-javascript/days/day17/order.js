// (The Module)
// This file contains the core logic and building blocks.

'use strict';

/**
 * STEP 1: Write subtotal(...prices) using a reduce callback.
 * Uses rest parameters to gather any number of arguments into an array.
 */
const subtotal = (...prices) => prices.reduce((sum, p) => sum + p, 0);

/**
 * STEP 2: Write discountBy(rate) as a factory returning an arrow.
 * This is a Higher-Order Function. It returns a new function that
 * remembers the 'rate' via a closure.
 */
const discountBy = rate => n => n * (1 - rate);

/**
 * STEP 3: Add withVat and toETB as small pure helpers.
 */
const withVat = n => n * 1.15; // Adds 15% VAT
const toETB = n => `${n.toFixed(2)} ETB`; // Formats as currency string

/**
 * STEP 4 & 5: Build makeReceiptMaker() with a private order number
 * and compose the functions.
 */
function makeReceiptMaker() {
    // Private state: this variable is hidden from the outside world
    let orderNo = 0;

    // Create a specific discounter function (10% off for members)
    const memberOff = discountBy(0.10);

    // Return the inner function (the closure)
    return function (...items) {
        orderNo++; // Increment the private order counter

        // COMPOSITION: logic flows from inside out
        // 1. Sum items -> 2. Apply Discount -> 3. Add VAT -> 4. Format string
        const gross = subtotal(...items);
        const net = withVat(memberOff(gross));

        return `#${orderNo}: ${toETB(net)}`;
    };
}

// Exporting (simulated for this exercise)
module.exports = { makeReceiptMaker };
