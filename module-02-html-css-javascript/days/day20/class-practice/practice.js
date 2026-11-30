// ==========================================
// SECTION 1: ASYNC BASICS (EVENT LOOP)
// ==========================================

// Log the first step of a synchronous sequence
console.log("1 — take order");
// Start a timer that runs a function after 2000 milliseconds (2 seconds)
setTimeout(() => {
    // This line runs inside the background timer, finishing last
    console.log("3 — food is ready");
}, 2000);
// Log the second step; this runs immediately while the timer waits
console.log("2 — serve next customer");
// Resulting print order: 1, 2, then 3

// --- CALLBACKS ---

// Define a function that accepts an ID and a function (callback) to run later
function getOrder(id, callback) {
    // Simulate a network delay of 1 second
    setTimeout(() => {
        // Execute the callback function with a mock order data object
        callback({ id: id, total: 240 });
    }, 1000);
}

// Call the function and provide an anonymous arrow function as the callback
getOrder(7, (order) => {
    // This line runs only after the 1-second delay is finished
    console.log(order.total);
});

// ==========================================
// SECTION 2: PROMISES
// ==========================================

// Create a new Promise object representing a future value
const order = new Promise((resolve, reject) => {
    // Simulate a success condition
    const ok = true;
    // If successful, call resolve to send the data to the .then() block
    if (ok) resolve({ id: 7, total: 240 });
    // If failed, call reject to send an error to the .catch() block
    else reject(new Error("kitchen closed"));
});

// --- HANDLING PROMISES (.then, .catch, .finally) ---

// Execute the getOrder function (which returns a promise)
getOrder(7)
    // The .then block runs if the promise succeeds (resolves)
    .then(order => {
        // Print the total from the order object
        console.log(order.total);
    })
    // The .catch block runs if the promise fails (rejects)
    .catch(err => {
        // Print the error message provided by the rejection
        console.log(err.message);
    })
    // The .finally block runs no matter what happened
    .finally(() => {
        // Useful for cleanup, like hiding a loading spinner icon
        hideSpinner();
    });

// --- CHAINING PROMISES ---

// Start by fetching a user object
getUser(1)
    // Take the user result and return a new promise to get their orders
    .then(user => getOrders(user.id))
    // Take the array of orders and return just the first order in the list
    .then(orders => orders[0])
    // Take that first order and print its total value
    .then(first => console.log(first.total))
    // A single catch handles a failure from ANY of the steps above
    .catch(err => console.log("failed:", err));

// --- PROMISE.ALL (PARALLEL) ---

// Start multiple independent network requests at the same time
Promise.all([
    fetch("/api/menu"),
    fetch("/api/specials"),
    fetch("/api/hours")
    // The .then only runs once ALL three requests have finished successfully
]).then(([menu, specials, hours]) => {
    // All three results are available here as an array
});

// ==========================================
// SECTION 3: ASYNC / AWAIT
// ==========================================

// Define a function marked as 'async' so it can use the 'await' keyword
async function showOrder(id) {
    // Pause execution of this function until the getOrder promise resolves
    const order = await getOrder(id);
    // Once the value is ready, log the total to the console
    console.log(order.total);
    // Async functions always return their result wrapped in a promise
    return order;
}

// --- ERROR HANDLING WITH TRY / CATCH ---

// Define an async function to load the UI menu
async function loadMenu() {
    // Use a try block to handle potential network errors
    try {
        // Wait for the server to respond with the menu resource
        const res = await fetch("/api/menu");
        // Wait for the response body to be parsed from JSON into a JS object
        const data = await res.json();
        // Pass the parsed data to a function that draws it on the screen
        render(data);
    } catch (err) {
        // If any 'await' above fails, execution jumps here to show an error
        showError("Could not load the menu");
    } finally {
        // Hide the loading spinner regardless of success or failure
        hideSpinner();
    }
}

// --- SEQUENTIAL VS PARALLEL AWAIT ---

// SEQUENTIAL: The second line waits for the first to finish (use if they depend on each other)
const user = await getUser(1);
const orders = await getOrders(user.id);

// PARALLEL: Both start at the same time (faster if they are independent)
const [menu, hours] = await Promise.all([
    fetch("/api/menu"),
    fetch("/api/hours")
]);

// ==========================================
// SECTION 4: FETCH & APIs
// ==========================================

// Convert a JSON string back into a JavaScript object
JSON.parse(text);
// Convert a JavaScript object into a JSON string for storage/sending
JSON.stringify(obj);

// --- THE FETCH PATTERN ---

// A clean wrapper for fetching and validating API data
async function getDishes() {
    // Request the dishes list from the server
    const res = await fetch("/api/dishes");
    // Check if the response status is NOT in the 200-299 success range
    if (!res.ok) {
        // Manually throw an error because fetch doesn't reject on 404/500 errors
        throw new Error("HTTP " + res.status);
    }
    // Wait for the body text to be parsed into a JavaScript array
    const dishes = await res.json();
    // Return the final data array
    return dishes;
}

// --- FETCH + DOM RENDERING ---

// Select the HTML element where the dishes will be listed
const list = document.querySelector("#dishes");
// Main function to drive the UI logic
async function load() {
    // Show a placeholder message while waiting for the network
    list.innerHTML = "Loading…";
    // Attempt the data fetch
    try {
        // Get the dishes using the helper function defined earlier
        const dishes = await getDishes();
        // Clear the "Loading..." message now that data has arrived
        list.innerHTML = "";
        // Loop through each dish object in the returned array
        dishes.forEach(d => {
            // Create a new empty <li> element for the DOM
            const li = document.createElement("li");
            // Fill the <li> with formatted text using template literals
            li.textContent = `${d.name} — ${d.price} ETB`;
            // Attach the new <li> to the parent <ul> list on the page
            list.append(li);
        });
    } catch (err) {
        // If the fetch fails, replace the list content with an error message
        list.innerHTML = "Could not load dishes.";
    }
}
// Run the load function immediately when the script runs
load();