/**
 * LIYU-CREDIT: CORE LOGIC
 * Highlighting Financial Engineering: Credit Scoring Logic
 */

// 1. CONSTANTS & REGEX
const STORAGE_KEY = "liyu_watchlist";
const ETHIO_PHONE_REGEX = /^(?:\+251|0)9\d{8}$/;
const API_SIMULATION_DELAY = 1000;

// 2. STATE OBJECT (Single Source of Truth)
const state = {
    borrowers: [],
    watchlist: [],
    searchQuery: "",
    isLoading: true
};

// 3. SELECTORS
const borrowerGrid = document.querySelector("#borrower-grid");
const watchlistUl = document.querySelector("#watchlist-items");
const totalExposureEl = document.querySelector("#total-exposure");
const searchInput = document.querySelector("#search-input");
const loanForm = document.querySelector("#loan-form");
const formError = document.querySelector("#form-error");
const loadingStatus = document.querySelector("#loading-status");

// 4. CORE FUNCTIONS

/**
 * Simulates an API fetch to load community credit data
 */
async function loadData() {
    state.isLoading = true;
    render();

    try {
        // In a real app, this would be: await fetch('api/borrowers')
        const mockData = [
            { id: 1, name: "Abebe Kebede", phone: "0911223344", history: 0.95, amount: 5000 },
            { id: 2, name: "Mulugeta Tesfaye", phone: "0922334455", history: 0.60, amount: 12000 },
            { id: 3, name: "Sara Belay", phone: "0944556677", history: 0.88, amount: 3500 },
            { id: 4, name: "Gidey Kibrom", phone: "0911889900", history: 0.45, amount: 25000 }
        ];

        await new Promise(resolve => setTimeout(resolve, API_SIMULATION_DELAY));
        state.borrowers = mockData;
        state.isLoading = false;
    } catch (err) {
        loadingStatus.textContent = "Error loading data.";
    }
    render();
}

/**
 * Quantitative Credit Score Logic (Financial Engineering Component)
 * Calculation: Base Score modified by repayment history and exposure ratio
 */
function calculateScore(history) {
    const score = Math.round(history * 100);
    if (score > 80) return { val: score, label: "Low Risk", color: "green" };
    if (score > 50) return { val: score, label: "Medium Risk", color: "orange" };
    return { val: score, label: "High Risk", color: "red" };
}

/**
 * Render Loop
 */
function render() {
    // A. Handle Loading State
    if (state.isLoading) {
        borrowerGrid.innerHTML = `<p>Fetching data from registry...</p>`;
        return;
    }

    // B. Filter Borrowers by Search
    const filtered = state.borrowers.filter(b =>
        b.name.toLowerCase().includes(state.searchQuery.toLowerCase())
    );

    // C. Render Main Grid
    if (filtered.length === 0) {
        borrowerGrid.innerHTML = `<p>No borrowers found matching "${state.searchQuery}"</p>`;
    } else {
        borrowerGrid.innerHTML = filtered.map(b => {
            const scoreObj = calculateScore(b.history);
            return `
                <article class="card" data-id="${b.id}">
                    <h3>${b.name}</h3>
                    <p>Phone: ${b.phone}</p>
                    <p>Trust Score: <span class="score-badge" style="color: ${scoreObj.color}">${scoreObj.val}%</span></p>
                    <p>Loan Amount: <strong>${b.amount.toLocaleString()} ETB</strong></p>
                    <button class="add-btn btn-primary">Watch Borrower</button>
                </article>
            `;
        }).join("");
    }

    // D. Render Watchlist (Using Map)
    if (state.watchlist.length === 0) {
        watchlistUl.innerHTML = "<li>No borrowers prioritized.</li>";
    } else {
        watchlistUl.innerHTML = state.watchlist.map(id => {
            const b = state.borrowers.find(item => item.id === id);
            return b ? `
                <li data-id="${b.id}">
                    ${b.name} (${b.amount} ETB)
                    <button class="rm-btn" aria-label="Remove">×</button>
                </li>
            ` : '';
        }).join("");
    }

    // E. Calculate Total Exposure (Using Reduce)
    const totalExposure = state.watchlist.reduce((sum, id) => {
        const b = state.borrowers.find(item => item.id === id);
        return sum + (b ? b.amount : 0);
    }, 0);
    totalExposureEl.innerHTML = `Total Monitored Exposure: ${totalExposure.toLocaleString()} ETB`;
}

// 5. EVENT HANDLERS

// Search Event
searchInput.addEventListener("input", (e) => {
    state.searchQuery = e.target.value;
    render();
});

// Event Delegation for Grid (Add to Watchlist)
borrowerGrid.addEventListener("click", (e) => {
    if (!e.target.matches(".add-btn")) return;
    const id = Number(e.target.closest(".card").dataset.id);

    // Guard Clause: Prevent Duplicates
    if (state.watchlist.includes(id)) return;

    state.watchlist.push(id);
    saveWatchlist();
    render();
});

// Event Delegation for Watchlist (Remove)
watchlistUl.addEventListener("click", (e) => {
    if (!e.target.matches(".rm-btn")) return;
    const id = Number(e.target.closest("li").dataset.id);
    state.watchlist = state.watchlist.filter(item => item !== id);
    saveWatchlist();
    render();
});

// Form Submission & Validation
loanForm.addEventListener("submit", (e) => {
    e.preventDefault();

    const name = document.querySelector("#form-name").value;
    const phone = document.querySelector("#form-phone").value;
    const amount = Number(document.querySelector("#form-amount").value);

    // Validation Guard Clauses
    if (!name || name.length < 3) {
        formError.textContent = "Please enter a valid full name.";
        return;
    }
    if (!ETHIO_PHONE_REGEX.test(phone)) {
        formError.textContent = "Invalid Ethiopian phone format (09xxxxxxxx).";
        return;
    }
    if (amount <= 0) {
        formError.textContent = "Amount must be greater than 0.";
        return;
    }

    // Success: Add new entry to state
    const newBorrower = {
        id: Date.now(),
        name,
        phone,
        history: Math.random(), // Simulate risk assessment
        amount
    };

    state.borrowers.push(newBorrower);
    formError.textContent = "";
    loanForm.reset();
    alert(`Borrower ${name} registered successfully!`);
    render();
});

// 6. PERSISTENCE using local storage
function saveWatchlist() {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(state.watchlist));
}

function init() {
    const saved = localStorage.getItem(STORAGE_KEY);
    if (saved) {
        state.watchlist = JSON.parse(saved);
    }
    loadData();
}

// Start Application
init();