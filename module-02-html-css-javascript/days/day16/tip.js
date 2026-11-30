
'use strict';

/**
 * IN-CLASS EXERCISE: TeleBirr Tip & Split Calculator
 * Goal: Calculate tiered tips, apply service fees via switch, and split the bill.
 */

// --- STEP 1: Define inputs and convert bill to a Number ---
// We simulate "input" from a form which always arrives as a string
const billRaw = "450";
const partySize = 3;
const paymentMethod = 'telebirr'; // Options: 'telebirr', 'cbebirr', 'cash'

// Convert string to number before doing math to avoid coercion bugs
const bill = Number(billRaw);

// --- STEP 2: Add a tiered tip ---
// 10% tip if bill is over 300 ETB, otherwise 5%
let tip;
if (bill > 300) {
    tip = bill * 0.10; // 10% for larger orders
} else {
    tip = bill * 0.05; // 5% for smaller orders
}

// --- STEP 5: Use a switch to add a service fee ---
// Different payment providers charge different processing fees
let serviceFee = 0;

switch (paymentMethod) {
    case 'telebirr':
        serviceFee = 2.50; // Flat fee for TeleBirr
        break;
    case 'cbebirr':
        serviceFee = 5.00; // Flat fee for CBE Birr
        break;
    case 'cash':
        serviceFee = 0;    // No fee for cash
        break;
    default:
        serviceFee = 0;
}

// --- STEP 3: Compute the total and the per-person amount ---
const total = bill + tip + serviceFee;
const perPerson = total / partySize;

// --- STEP 4: Print a clear message with a template literal ---
// Using backticks (``) allows us to embed variables easily with ${}
console.log(`
------- BILL SUMMARY -------
Original Bill:  ${bill} ETB
Tip Added:      ${tip.toFixed(2)} ETB
Service Fee:    ${serviceFee.toFixed(2)} ETB (${paymentMethod})
----------------------------
Total Amount:   ${total.toFixed(2)} ETB
Per Person:     ${perPerson.toFixed(2)} ETB
----------------------------
`);

