import { UserRepository } from "./UserRepository.js";

const app = document.querySelector("#userApp");
const repo = new UserRepository(app.dataset.apiBase);
const detailsUrl = app.dataset.detailsUrl;
const searchInput = document.querySelector("#userSearch");
const tbody = document.querySelector("#userTable tbody");

// Wait for typing to stop before sending a request.
let timer;

searchInput.addEventListener("input", () => {
    clearTimeout(timer);
    timer = setTimeout(async () => {
        try {
            const users = await repo.search(searchInput.value);
            tbody.innerHTML = "";
            users.forEach(user => addUserRow(user));
            hideError();
        } catch (err) {
            showError(err.message);
        }
    }, 300);
});

// ---------- Helpers ----------

function addUserRow(user) {
    const row = document.createElement("tr");
    row.dataset.id = user.id;
    row.innerHTML = `
        <td>${escapeHtml(user.firstName)}</td>
        <td>${escapeHtml(user.lastName)}</td>
        <td>${escapeHtml(user.email)}</td>
        <td><a href="${detailsUrl}/${encodeURIComponent(user.id)}">Details</a></td>`;
    tbody.appendChild(row);
}

function escapeHtml(text) {
    const div = document.createElement("div");
    div.textContent = text;
    return div.innerHTML;
}

function showError(message) {
    const alert = document.querySelector("#errorAlert");
    alert.textContent = message;
    alert.classList.remove("d-none");
}

function hideError() {
    document.querySelector("#errorAlert").classList.add("d-none");
}