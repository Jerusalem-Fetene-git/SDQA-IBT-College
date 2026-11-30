<!DOCTYPE HTML>

<html>

<head>
  <title>Untitled</title>
</head>

<body>
<script>
// ==========================================
// SECTION 1: CLIENT-SIDE STORAGE (BASICS)
// ==========================================

// Save a key-value pair where both must be strings
localStorage.setItem("lang", "am");
// Retrieve a value by its key (returns null if the key doesn't exist)
const lang = localStorage.getItem("lang");
// Delete a specific item from storage using its key
localStorage.removeItem("lang");
// Wipe all data stored by your website in this browser
localStorage.clear();

// --- THE SAVE / RESTORE PATTERN ---

// Select the dropdown or input element from the HTML
const select = document.querySelector("#lang");
// Look for a previously saved preference in localStorage
const saved = localStorage.getItem("lang");
// If a saved value exists, update the UI element to match it
if (saved) select.value = saved;
// Listen for whenever the user changes the selection
select.addEventListener("change", () => {
  // Immediately save the new selection to localStorage
  localStorage.setItem("lang", select.value);
});

// ==========================================
// SECTION 2: JSON & SERIALIZATION
// ==========================================

// Create a complex JavaScript object with multiple properties
const order = { name: "Almaz", total: 360 };
// Convert the object into a JSON string so it can be stored
const text = JSON.stringify(order);
// Convert the JSON string back into a functional JavaScript object
const back = JSON.parse(text);
// Access data from the restored object (results in the number 360)
back.total;

// --- STORING OBJECTS & ARRAYS ---

// Define an array of strings representing a shopping cart
let cart = ["Doro Wat", "Tibs"];
// Stringify the entire array to save it under one key
localStorage.setItem("cart", JSON.stringify(cart));
// Retrieve the raw string data from storage
const raw = localStorage.getItem("cart");
// If raw data exists, parse it; otherwise, default to an empty array
cart = raw ? JSON.parse(raw) : [];

// --- DEFENSIVE PROGRAMMING (SAFE PARSING) ---

// Define a function to load data without crashing the app
function loadCart() {
  // Start a try block to catch potential parsing errors
  try {
    // Attempt to get the string data from storage
    const rawData = localStorage.getItem("cart");
    // Return parsed data if found, or an empty list if null
    return rawData ? JSON.parse(rawData) : [];
  } catch (err) {
    // If the data is corrupt, return an empty array to prevent a crash
    return [];
  }
}

// ==========================================
// SECTION 3: FORMS & VALIDATION
// ==========================================

// Get the specific text value typed into an input field
const nameValue = document.querySelector("#name").value;
// Select the form element to control its submission process
const form = document.querySelector("#signup");

// Add a listener for the form's submit event
form.addEventListener("submit", (e) => {
  // Prevent the browser from refreshing the page automatically
  e.preventDefault();
  // Read the input and remove accidental spaces from the start/end
  const trimmedName = nameInput.value.trim();
});

// --- VALIDATION LOGIC ---

// Define a function that checks multiple fields for errors
function validate({ name, phone }) {
  // Return an error message if the name field is empty
  if (!name) return "Please enter your name.";
  // Return an error if the name is too short (less than 2 chars)
  if (name.length < 2) return "Name is too short.";
  // Return an error if the phone field is empty
  if (!phone) return "Phone is required.";
  // Return an empty string if all validation checks pass
  return "";
}

// Select the HTML element where error messages will be displayed
const msg = document.querySelector("#error");
// Define a function to safely display text to the user
function show(text) {
  // Set the text content (not innerHTML) to avoid security risks
  msg.textContent = text;
}

// ==========================================
// SECTION 4: REGULAR EXPRESSIONS (REGEX)
// ==========================================

// Define a pattern for 09 followed by exactly 8 digits
const basicPattern = /^09\d{8}$/;
// Test if a string matches the pattern (returns true)
basicPattern.test("0912345678");
// Test a string that fails the pattern (returns false)
basicPattern.test("12345");

// --- REAL-WORLD ETHIOPIAN PATTERNS ---

// Regex for Ethiopian phones starting with 0 or +251
const PHONE_REGEX = /^(?:\+251|0)9\d{8}$/;
// Verify the phone regex against a local format
PHONE_REGEX.test("0912345678");
// Verify the phone regex against an international format
PHONE_REGEX.test("+251912345678");
// Define a simple regex to check for a basic email structure
const EMAIL_REGEX = /^[\w.]+@[\w.]+\.\w+$/;
// Verify the email regex (returns true)
EMAIL_REGEX.test("almaz@example.et");

// --- PUTTING IT ALL TOGETHER ---

// Create a final validation function combining all skills
function finalValidate({ name, phone }) {
  // Check name length after trimming whitespace
  if (name.trim().length < 2) return "Enter your full name.";
  // Use the phone regex to verify the phone format
  if (!PHONE_REGEX.test(phone)) return "Enter a valid phone.";
  // Indicate success with an empty string
  return "";
}
</script>
</body>

</html>