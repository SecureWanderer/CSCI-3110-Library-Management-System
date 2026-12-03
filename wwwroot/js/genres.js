import { GenreRepository } from "./GenreRepository.js";

const app = document.querySelector("#genreApp");
const token = document.querySelector(
  'input[name="__RequestVerificationToken"]',
).value;
const repo = new GenreRepository(app.dataset.apiBase, token);
const tbody = document.querySelector("#genreTable tbody");
const tableWrap = document.querySelector("#genreTableWrap");
const emptyState = document.querySelector("#emptyState");
const createForm = document.querySelector("#createGenreForm");
const deleteModalEl = document.querySelector("#deleteModal");
const deleteModal = bootstrap.Modal.getOrCreateInstance(deleteModalEl);
const deleteForm = document.querySelector("#deleteGenreForm");

let allGenres = [];

loadGenres();

async function loadGenres() {
  try {
    allGenres = await repo.readAll();
    showGenres();
  } catch (err) {
    tbody.innerHTML = "";
    showError(err.message);
  }
}

// When the modal closes (Cancel, X, Esc, backdrop, or after deleting), clear its error.
deleteModalEl.addEventListener("hidden.bs.modal", () => {
  deleteModalEl.querySelector(".modal-error").classList.add("d-none");
});

// Create
createForm.addEventListener("submit", async (e) => {
  e.preventDefault();
  hideAlerts();
  const name = createForm.elements["Name"].value.trim();
  if (!name) return;

  if (allGenres.some((g) => g.name.toLowerCase() === name.toLowerCase())) {
    showError(`The genre '${name}' already exists.`);
    return;
  }

  try {
    const genre = await repo.create({ name });
    allGenres.push(genre);
    showGenres();
    createForm.reset();
    showSuccess(`Genre '${genre.name}' was added.`);
  } catch (err) {
    showError(err.message);
  }
});

// Delete, step 1: fill in and open the confirmation modal.
document.querySelector("#genreTable").addEventListener("click", (e) => {
  const button = e.target.closest(".delete-btn");
  if (!button) return;
  hideAlerts();
  const genre = allGenres.find((g) => g.id === Number(button.dataset.id));
  deleteForm.elements["Id"].value = genre.id;
  document.querySelector("#deleteName").textContent = genre.name;
  document.querySelector("#deleteBookCount").textContent = genre.bookCount;
  deleteModal.show();
});

// Delete, step 2: DELETE /api/genres/{id}
deleteForm.addEventListener("submit", async (e) => {
  e.preventDefault();
  const id = Number(deleteForm.elements["Id"].value);
  try {
    await repo.delete(id);
    const removed = allGenres.find((g) => g.id === id);
    allGenres = allGenres.filter((g) => g.id !== id);
    showGenres();
    deleteModal.hide();
    showSuccess(`Genre '${removed.name}' was deleted.`);
  } catch (err) {
    showError(err.message);
  }
});

// ---------- Helpers ----------
function showGenres() {
  tbody.innerHTML = "";
  [...allGenres]
    .sort((a, b) => a.name.localeCompare(b.name))
    .forEach((genre) => addGenreRow(genre));

  const isEmpty = allGenres.length === 0;
  emptyState.classList.toggle("d-none", !isEmpty);
  tableWrap.classList.toggle("d-none", isEmpty);
}

function addGenreRow(genre) {
  const row = document.createElement("tr");
  row.dataset.id = genre.id;
  row.innerHTML = `
    <td class="cell-title">${escapeHtml(genre.name)}</td>
    <td class="text-end">${genre.bookCount}</td>
    <td class="text-end">
        <button type="button" class="btn btn-sm btn-outline-danger delete-btn" data-id="${genre.id}">Delete</button>
    </td>`;
  tbody.appendChild(row);
}

// Escaping data before using innerHTML prevents cross-site scripting (XSS).
function escapeHtml(text) {
  const div = document.createElement("div");
  div.textContent = text;
  return div.innerHTML;
}

// Show the error inside the open modal if there is one (the page behind it is
// covered by the backdrop); otherwise show it at the top of the page.
function showError(message) {
  const alert =
    document.querySelector(".modal.show .modal-error") ??
    document.querySelector("#errorAlert");
  alert.textContent = message;
  alert.classList.remove("d-none");
}

function showSuccess(message) {
  const alert = document.querySelector("#successAlert");
  alert.textContent = message;
  alert.classList.remove("d-none");
}

function hideAlerts() {
  document.querySelector("#errorAlert").classList.add("d-none");
  document.querySelector("#successAlert").classList.add("d-none");
}
