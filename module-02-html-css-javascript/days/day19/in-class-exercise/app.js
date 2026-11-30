// This file implements the logic using the steps from page 28.
// --- STATE ---
// Step 1: Hold items in an array
let items = [];

// --- SELECTORS ---
const form = document.querySelector("#add-form");
const nameIn = document.querySelector("#name");
const list = document.querySelector("#list");
const count = document.querySelector("#count");

// --- RENDER FUNCTION ---
// Step 1: Write render() to rebuild the list from the array
function render() {
    // Clear the current list
    list.innerHTML = "";

    items.forEach(it => {
        const li = document.createElement("li");
        li.textContent = it.name;

        // Step 5: Use data-id on each row
        li.dataset.id = it.id;

        // Step 6: Style bought state with a class
        if (it.done) li.classList.add("done");

        // Create the delete button
        const x = document.createElement("button");
        x.textContent = "×";
        x.className = "del";

        li.append(x);
        list.append(li);
    });

    // Step 3: Show a live count of items
    // (Optionally: filter to only show items NOT done)
    const remaining = items.filter(i => !i.done).length;
    count.textContent = `${remaining} items remaining`;
}

// --- EVENT HANDLERS ---

// Step 2: Form submit logic
form.addEventListener("submit", (e) => {
    e.preventDefault(); // Stop page reload

    const name = nameIn.value.trim();
    if (!name) return; // Basic validation

    // Push new object with unique ID
    items.push({
        id: Date.now(),
        name: name,
        done: false
    });

    nameIn.value = ""; // Clear input
    render(); // Re-render UI
});

// Step 4: Delegate clicks on the list (One listener for toggle AND delete)
list.addEventListener("click", (e) => {
    const li = e.target.closest("li");
    if (!li) return;

    const id = Number(li.dataset.id);

    // If the red "x" was clicked, remove the item
    if (e.target.matches(".del")) {
        items = items.filter(i => i.id !== id);
    }
    // Otherwise, toggle the "done" state
    else {
        const it = items.find(i => i.id === id);
        if (it) it.done = !it.done;
    }

    render(); // Re-render UI
});

// Initial render call
render();