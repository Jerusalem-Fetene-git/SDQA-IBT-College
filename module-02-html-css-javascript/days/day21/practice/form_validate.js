document.getElementById('myForm').addEventListener('submit', function(e) {
    e.preventDefault(); // Stop form from refreshing the page

    // 1. Define Regex Patterns
    const nameRegex = /^[a-zA-Z\s]{2,30}$/;
    const passRegex = /^(?=.*\d)(?=.*[!@#$%^&*])(?=.*[a-z])(?=.*[A-Z]).{8,}$/;
    const codeRegex = /^\+?\d{1,4}$/;
    const phoneRegex = /^\d{7,10}$/;

    // 2. Get Values
    const name = document.getElementById('name').value;
    const password = document.getElementById('password').value;
    const countryCode = document.getElementById('countryCode').value;
    const phone = document.getElementById('phone').value;

    // 3. Validation Checks
    let isValid = true;

    // Validate Name
    if (!nameRegex.test(name)) {
        document.getElementById('nameError').innerText = "Invalid Name (2-30 letters only)";
        isValid = false;
    } else { document.getElementById('nameError').innerText = ""; }

    // Validate Password
    if (!passRegex.test(password)) {
        document.getElementById('passwordError').innerText = "Must have 8+ chars, 1 uppercase, 1 digit, 1 special char";
        isValid = false;
    } else { document.getElementById('passwordError').innerText = ""; }

    // Validate Country Code
    if (!codeRegex.test(countryCode)) {
        document.getElementById('codeError').innerText = "Invalid Code (e.g., +1)";
        isValid = false;
    } else { document.getElementById('codeError').innerText = ""; }

    // Validate Phone
    if (!phoneRegex.test(phone)) {
        document.getElementById('phoneError').innerText = "Invalid Phone (7-10 digits)";
        isValid = false;
    } else { document.getElementById('phoneError').innerText = ""; }

    if (isValid) alert("Form is valid and ready to submit!");
});