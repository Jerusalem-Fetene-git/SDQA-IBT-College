// Configuration
const API_URL = 'https://jsonplaceholder.typicode.com/users';
const userGrid = document.getElementById('userGrid');
const searchInput = document.getElementById('searchInput');
const loader = document.getElementById('loader');
const errorMsg = document.getElementById('errorMessage');

let allUsers = []; // Local storage for the fetched data

/**
 * Fetch data from the API
 */
async function fetchUsers() {
    try {
        const response = await fetch(API_URL);
        if (!response.ok) throw new Error('Network response was not ok');

        allUsers = await response.json();
        renderUsers(allUsers);
    } catch (error) {
        console.error('Error fetching users:', error);
        errorMsg.classList.remove('hidden');
    } finally {
        loader.classList.add('hidden');
    }
}

/**
 * Render user cards to the DOM
 * @param {Array} users
 */
function renderUsers(users) {
    userGrid.innerHTML = ''; // Clear current grid

    if (users.length === 0) {
        userGrid.innerHTML = '<p style="text-align:center; grid-column: 1/-1;">No users found.</p>';
        return;
    }

    users.forEach(user => {
        const card = document.createElement('div');
        card.className = 'user-card';
        card.innerHTML = `
            <h3>${user.name}</h3>
            <p><strong>@</strong> ${user.username}</p>
            <p>📧 ${user.email}</p>
            <div class="meta">
                <p>📍 ${user.address.city}</p>
                <p>🏢 ${user.company.name}</p>
            </div>
        `;
        userGrid.appendChild(card);
    });
}

/**
 * Filter users based on search input
 */
searchInput.addEventListener('input', (e) => {
    const searchTerm = e.target.value.toLowerCase();

    const filteredUsers = allUsers.filter(user => {
        return (
            user.name.toLowerCase().includes(searchTerm) ||
            user.email.toLowerCase().includes(searchTerm)
        );
    });

    renderUsers(filteredUsers);
});

// Initialize the app
document.addEventListener('DOMContentLoaded', fetchUsers);