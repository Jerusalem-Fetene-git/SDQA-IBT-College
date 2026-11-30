// ==========================================
// SECTION 1: ARRAYS & ARRAY METHODS
// ==========================================

// --- Basic Access & Mutation (Slide 6) ---
const menu = ['Doro Wat', 'Tibs', 'Shiro']; // Create an array of string values representing a menu
menu[0]; // Access the first element of the array using index 0 ("Doro Wat")
menu.length; // Get the total number of items currently in the array (3)
menu[menu.length - 1]; // Dynamically access the last item in the array ("Shiro")
menu.push("Firfir"); // Add a new string element "Firfir" to the very end of the array
menu.pop(); // Remove the last item from the array (removes "Firfir")
menu.includes("Tibs"); // Check if the array contains the value "Tibs" (returns true)
menu.indexOf("Shiro"); // Find the index position of "Shiro" (returns 2)

// --- Map: Transforming Arrays (Slide 7) ---
const prices = [120, 200, 160]; // Define an array of numerical prices in ETB
const withVat = prices.map(p => p * 1.15); // Create a new array by multiplying each price by 1.15 (15% VAT)
const labels = menu.map(d => `🏷️ ${d}`); // Transform menu items into string labels using template literals

// --- Filter & Find: Selecting Items (Slide 8) ---
const dishes = [ // Create an array of objects representing menu records
    { name: "Tibs", price: 200, veg: false }, // Item 0
    { name: "Shiro", price: 120, veg: true }, // Item 1
    { name: "Misir", price: 110, veg: true }, // Item 2
]; // End of dishes array
const veggies = dishes.filter(d => d.veg); // Return a new array containing only items where 'veg' is true
const cheap = dishes.filter(d => d.price < 150); // Return a new array of items costing less than 150
const shiro = dishes.find(d => d.name === "Shiro"); // Find and return the single first object named "Shiro"

// --- Reduce & Chaining (Slide 9) ---
const totalPrices = prices.reduce((sum, p) => sum + p, 0); // Calculate the sum of all prices starting from 0
const vegBill = dishes // Start a chain with the dishes array
    .filter(d => d.veg) // Filter out non-vegetarian items
    .map(d => d.price) // Create an array of just the prices of the filtered items
    .reduce((s, p) => s + p, 0); // Sum up those vegetarian prices (results in 230)

// ==========================================
// SECTION 2: OBJECTS
// ==========================================

// --- Object Basics (Slide 11) ---
const customer = { // Declare an object representing a customer record
    name: "Almaz Bekele", // String property for name
    phone: "+251911234567", // String property for phone number
    city: "Addis Ababa", // String property for city
    member: true, // Boolean property for membership status
}; // End of customer object
customer.name; // Access the name property using dot notation
customer["phone"]; // Access the phone property using bracket notation
customer.member = false; // Update an existing property value
customer.email = "a@x.et"; // Dynamically add a new property (email) to the object
Object.keys(customer); // Return an array of all property names (keys) in the object
Object.values(customer); // Return an array of all property values in the object
Object.entries(customer); // Return an array of arrays, each containing a [key, value] pair
const hasName = "name" in customer; // Check if the property "name" exists in the object (true)

// --- Methods & "this" (Slide 12) ---
const account = { // Declare an object with data and behavior
    owner: "Dawit", // Property for the owner's name
    balance: 5000, // Initial balance in ETB
    deposit(amount) { // Define a method (function inside an object)
        this.balance += amount; // Use 'this' to refer to this specific object's balance
        return this.balance; // Return the updated balance
    }, // End of method
}; // End of object
account.deposit(1500); // Call the method to add 1500 to the balance (results in 6500)

// --- Nested Data (Slide 13) ---
const order = { // Define a complex nested object
    id: 1042, // Numerical ID
    customer: "Tigist Mengistu", // Customer name string
    items: [ // Property containing an array of objects
        { name: "Tibs", qty: 2, price: 200 }, // First item in sub-array
        { name: "Shiro", qty: 1, price: 120 }, // Second item in sub-array
    ], // End of items array
}; // End of order object
const firstName = order.items[0].name; // Drill down into the object and array to get "Tibs"
const itemCount = order.items.length; // Check the length of the nested items array
const orderTotal = order.items.reduce((s, i) => s + i.qty * i.price, 0); // Calculate total for nested items

// --- Looping over Objects (Slide 14) ---
const itemPrices = { tibs: 200, shiro: 120 }; // Simple key-value pair object
for (const dish of Object.keys(itemPrices)) { // Loop through an array of the keys
    console.log(dish); // Print each key (dish name) to the console
} // End of for...of loop
for (const [dish, price] of Object.entries(itemPrices)) { // Destructure each [key, value] pair while looping
    console.log(`${dish}: ${price} ETB`); // Print a formatted string using the destructured variables
} // End of for...of entries loop

// ==========================================
// SECTION 3: DESTRUCTURING, SPREAD & REST
// ==========================================

// --- Destructuring (Slide 16) ---
const user = { name: "Hanna", city: "Bole" }; // Define a user object
const { name, city } = user; // Extract 'name' and 'city' into standalone variables
const { name: who, member = false } = user; // Extract name as 'who' and provide a default for 'member'
const [first, second] = ["Tibs", "Shiro"]; // Extract array items based on their position (index)
function card({ name, price }) { /* do something */ } // Destructure object properties directly in function parameters

// --- Spread Operator (Slide 17) ---
const menuArray = ["Tibs", "Shiro"]; // Define an array
const copy = [...menuArray]; // Create a shallow copy of the array (not a reference)
const fullMenu = [...menuArray, "Firfir", "Buna"]; // Merge an existing array into a new one with more items
const userObj = { name: "Eyob", city: "Piassa" }; // Define a user object
const updatedUser = { ...userObj, city: "Kazanchis" }; // Copy object and override the 'city' property

// --- Rest Pattern (Slide 18) ---
const [winner, ...others] = ["Almaz", "Dawit", "Hanna"]; // 'winner' gets index 0, 'others' gets an array of the rest
const { id, ...rest } = order; // Pull out 'id' into its own variable and group remaining keys into 'rest'

// --- Safe Access (Slide 19) ---
const safeOrder = { customer: { name: "Sami" } }; // Define nested object
const customerName = safeOrder.customer?.name; // Access name safely; if customer is missing, returns undefined
const paymentMethod = safeOrder.payment?.method; // Safely returns undefined because 'payment' doesn't exist
const fee = safeOrder.fee ?? 60; // Use 60 as a default value if 'fee' is null or undefined

// ==========================================
// SECTION 4: MODULES & PIPELINES
// ==========================================

// --- Modules Logic (Slide 21) ---
// (In pricing.js)
export const VAT = 0.15; // Export a constant for use in other files
export const withVat = n => n * (1 + VAT); // Export a named function to calculate VAT
export default function format(n) { return `${n.toFixed(2)} ETB`; } // Export a default function for formatting currency

// (In app.js)
import format, { withVat, VAT } from "./pricing.js"; // Import the default and named exports from the local file
const formattedValue = format(withVat(480)); // Use the imported functions to calculate and format (results in "552.00 ETB")

// --- Putting it all together: Data Pipeline (Slide 23) ---
const orders = [ // Define source data
    { id: 1, items: [{ p: 200, q: 2 }], vip: true }, // Order 1 (VIP)
    { id: 2, items: [{ p: 120, q: 1 }], vip: false }, // Order 2 (Standard)
]; // End of data
const calcTotal = ({ items }) => items.reduce((s, { p, q }) => s + p * q, 0); // Function to sum items using destructuring
const report = orders // Start the pipeline
    .filter(o => o.vip) // Step 1: Keep only the VIP orders
    .map(o => ({ ...o, total: calcTotal(o) })) // Step 2: Copy the object and add a new 'total' field
    .map(o => `#${o.id}: ${o.total} ETB`); // Step 3: Transform into a human-readable string label
// Final result in 'report': ["#1: 400 ETB"]