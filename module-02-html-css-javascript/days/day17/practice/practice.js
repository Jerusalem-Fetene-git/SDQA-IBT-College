// ==========================================
// SECTION 1: FUNCTION BASICS
// ==========================================

// --- Declaring & Calling Functions (Slide 6) ---
function addVat(amount) { // Define a function named addVat that takes an input called amount
    return amount * 1.15; // Multiply the amount by 1.15 to add 15% VAT and return the result
} // End of function definition
addVat(480); // Call the function with 480 as the argument; returns 552
addVat(1000); // Call the function with 1000 as the argument; returns 1150

// --- Declarations vs Expressions (Slide 7) ---
greet(); // Call the function; this works because declarations are "hoisted" (moved to the top)
function greet() { // Declare a function using the function keyword
    return "Selam!"; // Return the string "Selam!"
} // End of function declaration

const greetExp = function () { // Store an anonymous function inside a constant variable (Expression)
    return "Selam!"; // Return the string "Selam!"
}; // End of function expression
greetExp(); // Function expressions must be called AFTER they are defined in the code

// --- Parameters, Defaults & Rest (Slide 8) ---
function deliveryFee(total, rate = 0.05) { // Define a function with a default value for the rate parameter
    return total * rate; // Multiply total by rate and return the result
} // End of function
deliveryFee(1000); // Calls with 1000; uses default rate (0.05) to return 50
deliveryFee(1000, 0.10); // Calls with 1000 and 0.10; returns 100

function totalBill(...prices) { // Use "rest parameters" to collect any number of inputs into an array named prices
    let sum = 0; // Initialize a variable sum at zero
    for (const p of prices) sum += p; // Loop through every price in the array and add it to the sum
    return sum; // Return the final calculated total
} // End of function
totalBill(120, 200, 160); // Passes three numbers; the function treats them as an array and returns 480

// --- Arrow Functions (Slide 9) ---
const vat1 = function (n) { return n * 0.15; }; // A standard function expression for 15% VAT
const vat2 = (n) => { return n * 0.15; }; // The same logic rewritten as an arrow function with curly braces
const vat3 = n => n * 0.15; // The most concise arrow form: one parameter needs no brackets and return is implicit
vat3(480); // Call the concise arrow function; returns 72

// ==========================================
// SECTION 2: SCOPE & CLOSURES
// ==========================================

// --- Basic Closure (Slide 11) ---
function makeGreeter(city) { // Define a function that "factory-produces" other functions
    return function (name) { // Return a new inner function that takes name as input
        return `Selam ${name}, from ${city}`; // The inner function "remembers" the city variable from its birthplace
    }; // End of inner function
} // End of outer function
const addis = makeGreeter("Addis Ababa"); // Create a specific version of the function where city is "Addis Ababa"
addis("Almaz"); // Call the specific version; returns "Selam Almaz, from Addis Ababa"

// --- Private State Closure (Slide 12) ---
function makeQueue() { // Define a function to create a private counter
    let number = 0; // This variable is private; it cannot be reached from outside this function
    return { // Return an object containing two methods that can reach the private variable
        next() { number++; return number; }, // Method to increment the private number and return it
        current() { return number; }, // Method to just look at the private number without changing it
    }; // End of returned object
} // End of function
const bank = makeQueue(); // Create a counter for a bank branch
bank.next(); // Increments number to 1 and returns it
bank.next(); // Increments number to 2 and returns it
bank.current(); // Returns 2

// --- Closure Trap & Fix (Slide 13) ---
for (let i = 1; i <= 3; i++) { // Using 'let' creates a unique variable 'i' for every single loop turn
    setTimeout(() => console.log(i), 0); // The closure for each timer captures its own unique 'i'
} // Prints 1, 2, 3 in the console correctly

// --- Safeguard Wrapper (Slide 14) ---
function once(fn) { // Define a function that takes another function 'fn' as an input
    let called = false; // A private flag to track if 'fn' has been executed
    return function (...args) { // Return a wrapper function that collects all arguments
        if (called) return; // If the flag is true, stop and do nothing
        called = true; // Set the flag to true so the next call will be blocked
        return fn(...args); // Execute the original function 'fn' and return its result
    }; // End of wrapper
} // End of outer function

// ==========================================
// SECTION 3: HIGHER-ORDER FUNCTIONS
// ==========================================

// --- Functions as Values (Slide 16) ---
const vat = n => n * 0.15; // Store an arrow function in a variable
const ops = [vat, n => n * 2]; // Functions can be stored inside arrays just like numbers or strings
// apply(480, vat); // Functions can be passed as arguments to other functions

// --- Callbacks (Slide 17) ---
function forEachPrice(prices, action) { // Higher-order function that takes a list and a "callback" function
    for (const p of prices) { // Loop through each price in the array
        action(p); // Call the "callback" function 'action' and pass the current price into it
    } // End of loop
} // End of function
forEachPrice([120, 200, 160], price => { // Call the function and provide the "action" logic right here
    console.log(`${price} ETB`); // This arrow function is the callback; it prints the price with currency
}); // End of call

// --- Function Factories (Slide 18) ---
function discountBy(percent) { // Higher-order function that returns a custom discount function
    return price => price * (1 - percent); // Returns an arrow function that uses the captured 'percent'
} // End of factory
const member = discountBy(0.10); // Create a function specifically for 10% member discount
const sale = discountBy(0.25); // Create a function specifically for 25% sale discount
member(1000); // Uses the 10% version; returns 900
sale(1000); // Uses the 25% version; returns 750

// --- Composition (Slide 19) ---
const addVatCalc = n => n * 1.15; // Small pure helper to add VAT
const addService = n => n + 30; // Small pure helper to add a flat service fee
const toETB = n => `${n.toFixed(2)} ETB`; // Small pure helper to format a number as a string
const pipe = (...fns) => x => fns.reduce((acc, fn) => fn(acc), x); // A HOF that builds a processing pipeline
const checkout = pipe(addVatCalc, addService, toETB); // Compose the helpers into a single 'checkout' function
checkout(480); // Runs 480 through all three functions; returns "582.00 ETB"

// ==========================================
// SECTION 4: THE SMALL MODULE (Slide 22-24)
// ==========================================

// --- Part 1: The Building Blocks ---
const subtotal = (...prices) => prices.reduce((sum, p) => sum + p, 0); // Helper to sum any number of prices
const discounter = rate => n => n * (1 - rate); // Factory (HOF) to create discount functions
const vatHelper = n => n * 1.15; // Helper to add 15% tax
const currencyFormat = n => `${n.toFixed(2)} ETB`; // Helper to format currency string

// --- Part 2: Wiring with Closure ---
function makeReceiptMaker() { // Factory that uses a closure to maintain private state
    let orderNo = 0; // Private variable that persists across calls to the returned function
    const memberOff = discounter(0.10); // Pre-build a 10% discount function using our factory
    return function (...items) { // Return the actual receipt-making function
        orderNo++; // Increment the private order counter every time a receipt is made
        const gross = subtotal(...items); // Calculate the sum of the input item prices
        const net = vatHelper(memberOff(gross)); // Apply discount FIRST, then apply VAT to the discounted amount
        return `#${orderNo}: ${currencyFormat(net)}`; // Return a formatted string with the order # and final price
    }; // End of inner function
} // End of outer function

// --- Running the Module ---
const receipt = makeReceiptMaker(); // Initialize the closure; orderNo starts at 0
receipt(220, 180, 120); // First call; returns "#1: 538.20 ETB"
receipt(140, 60); // Second call; orderNo is remembered; returns "#2: 207.00 ETB"