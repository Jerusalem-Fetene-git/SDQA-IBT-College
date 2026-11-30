// ==========================================
// SECTION 1: SELECTING & READING THE DOM
// ==========================================

// --- SELECTING ELEMENTS (Slide 7) ---

// Select a single element by its unique ID attribute
const listById = document.getElementById("list");
// Select the first <h1> element found in the document
const title = document.querySelector("h1");
// Select the first element with the class name "item"
const firstItem = document.querySelector(".item");
// Select all elements with the class "item" and return them as a NodeList
const items = document.querySelectorAll(".item");
// Access the length property to see how many items were found
console.log(items.length);

// --- READING CONTENT & VALUES (Slide 8) ---

// Find the heading element again
const h1 = document.querySelector("h1");
// Read the plain text visible inside the heading
console.log(h1.textContent);
// Find an input field by its ID
const input = document.querySelector("#qty");
// Read the current text typed into the input (always returns a string)
console.log(input.value);
// Convert the string value from the input into a real number for math
const quantity = Number(input.value);
// Find a list item to check its attributes
const li = document.querySelector(".item");
// Read the value of the "class" attribute from the HTML tag
console.log(li.getAttribute("class"));
// Access custom data attributes (data-id) using the dataset object
console.log(li.dataset.id);

// --- NODELIST VS ARRAY (Slide 9) ---

// Get a NodeList of all items
const allItems = document.querySelectorAll(".item");
// NodeLists support forEach directly to loop through elements
allItems.forEach(item => console.log(item.textContent));
// Use the spread operator [...] to turn a NodeList into a real Array
const namesArray = [...allItems].map(item => item.textContent);
// Alternatively, use Array.from() to convert the list for array methods
const namesArray2 = Array.from(allItems).map(item => item.textContent);

// ==========================================
// SECTION 2: CHANGING THE DOM
// ==========================================

// --- UPDATING TEXT & STYLES (Slide 11) ---

// Select the heading to modify it
const mainHeader = document.querySelector("h1");
// Overwrite the existing text content with new text
mainHeader.textContent = "Addis Market — Bole";
// Add a new CSS class to the element's class list
mainHeader.classList.add("active");
// Remove a specific CSS class from the element
mainHeader.classList.remove("hidden");
// Add the class if it's missing, or remove it if it's already there
mainHeader.classList.toggle("done");
// Apply an inline CSS style directly to the element
mainHeader.style.color = "crimson";

// --- CREATING & INSERTING ELEMENTS (Slide 12) ---

// Select the parent list where the new item will go
const parentList = document.querySelector("#list");
// Create a new <li> element in the browser's memory
const newLi = document.createElement("li");
// Set the text for the newly created list item
newLi.textContent = "Shiro";
// Add a class name to the new element
newLi.classList.add("item");
// Set a unique data ID on the new element
newLi.dataset.id = "12";
// Attach the new element as the last child of the parent list
parentList.append(newLi);
// Attach the new element as the first child of the parent list
parentList.prepend(newLi);

// --- REMOVING ELEMENTS (Slide 13) ---

// Select an element you want to get rid of
const itemToRemove = document.querySelector(".item");
// Delete the selected element from the page entirely
itemToRemove.remove();
// Select a list to empty it out
const listToClear = document.querySelector("#list");
// Set innerHTML to an empty string to remove all children at once
listToClear.innerHTML = "";

// --- RENDERING FROM DATA (Slide 14) ---

// Define an array of objects representing the data (Source of Truth)
const cart = [
    { name: "Teff", qty: 2 },
    { name: "Berbere", qty: 1 },
];
// Define a function to sync the HTML with the data array
function render() {
    // Find the list in the DOM
    const listEl = document.querySelector("#list");
    // Clear existing items to prevent duplicates
    listEl.innerHTML = "";
    // Loop through each object in the data array
    cart.forEach(item => {
        // Create a new list item tag
        const li = document.createElement("li");
        // Fill the tag with data using a template literal
        li.textContent = `${item.name} × ${item.qty}`;
        // Add the finished tag to the page
        listEl.append(li);
    });
}
// Run the function to display the initial data
render();

// ==========================================
// SECTION 3: EVENTS & HANDLERS
// ==========================================

// --- EVENT LISTENERS (Slide 16) ---

// Find a button element by its ID
const btn = document.querySelector("#add");
// Attach a click listener using a standard function
btn.addEventListener("click", function (e) {
    // Log a message when the button is pressed
    console.log("clicked!");
    // Access the specific element that was clicked via the event object
    console.log(e.target);
});
// Attach another click listener using a shorter arrow function
btn.addEventListener("click", (e) => {
    // Call a custom function when the event happens
    handleAdd();
});

// --- EVENT DELEGATION (Slide 18) ---

// Select the parent container (the list)
const itemsList = document.querySelector("#list");
// Listen for clicks on the entire list instead of individual items
itemsList.addEventListener("click", (e) => {
    // Find the closest <li> ancestor of the clicked element (the row)
    const li = e.target.closest("li");
    // If the click wasn't inside an <li>, stop the function
    if (!li) return;
    // Get the ID of the item from its data attribute
    const id = li.dataset.id;
    // Use that ID to perform an action, like deleting the item
    removeItem(id);
});

// --- FORM HANDLING (Slide 19) ---

// Select the form and its input field
const addForm = document.querySelector("#add-form");
const nameIn = document.querySelector("#name");
// Listen for the "submit" event on the form (catches button clicks and Enter key)
addForm.addEventListener("submit", (e) => {
    // Stop the browser from refreshing the page (default behavior)
    e.preventDefault();
    // Read the input value and remove extra whitespace
    const name = nameIn.value.trim();
    // If the input is empty, stop the function
    if (!name) return;
    // Add the new item to the data array
    cart.push({ name, qty: 1 });
    // Re-run the render function to update the screen
    render();
    // Clear all fields in the form
    addForm.reset();
});

// ==========================================
// SECTION 4: PROJECT LOGIC (Slide 22-23)
// ==========================================

// Initialize an empty array to hold the shopping list items
let shoppingItems = [];
// Select the project's form and input
const projectForm = document.querySelector("#add-form");
const projectNameInput = document.querySelector("#name");
const projectList = document.querySelector("#list");
const projectCount = document.querySelector("#count");

// Handle adding new items
projectForm.addEventListener("submit", (e) => {
    // Prevent page reload
    e.preventDefault();
    // Get and clean the input text
    const name = projectNameInput.value.trim();
    // Validate that the name isn't empty
    if (!name) return;
    // Add a new object with a unique timestamp ID to the array
    shoppingItems.push({ id: Date.now(), name, done: false });
    // Clear the input box
    projectNameInput.value = "";
    // Update the display
    renderProject();
});

// Handle toggling and deleting via delegation
projectList.addEventListener("click", (e) => {
    // Find the list item row that was clicked
    const li = e.target.closest("li");
    // Convert the data-id string into a number
    const id = Number(li.dataset.id);
    // Check if the specific delete button (x) was clicked
    if (e.target.matches(".del")) {
        // Filter the array to remove the item with that ID
        shoppingItems = shoppingItems.filter(i => i.id !== id);
    } else {
        // Find the item in the array to toggle its status
        const item = shoppingItems.find(i => i.id === id);
        // Flip the boolean value of the "done" property
        item.done = !item.done;
    }
    // Re-render the list to show changes
    renderProject();
});

// Reusable function to draw the list based on the array
function renderProject() {
    // Clear the current list items
    projectList.innerHTML = "";
    // Create a DOM element for every item in the array
    shoppingItems.forEach(it => {
        // Create the <li>
        const li = document.createElement("li");
        // Set text to the item name
        li.textContent = it.name;
        // Store the ID for identification later
        li.dataset.id = it.id;
        // If the item is marked as done, add the "done" CSS class
        if (it.done) li.classList.add("done");
        // Create a delete button
        const x = document.createElement("button");
        // Set button text to an X
        x.textContent = "×";
        // Add the "del" class for CSS and event matching
        x.className = "del";
        // Put the button inside the <li>
        li.append(x);
        // Put the <li> inside the <ul>
        projectList.append(li);
    });
    // Update the counter text to show the total number of items
    projectCount.textContent = shoppingItems.length + " items";
}