import { BookRepository } from "./BookRepository.js";
import { LoanRepository } from "./LoanRepository.js";

// The API's address comes from the controller, through the view.
const app = document.querySelector("#browseApp");
const token = document.querySelector(
  'input[name="__RequestVerificationToken"]',
).value;
const bookRepo = new BookRepository(app.dataset.bookApiBase);
const loanRepo = new LoanRepository(app.dataset.loanApiBase, token);
const isSignedIn = app.dataset.signedIn === "true";
const loginUrl = app.dataset.loginUrl;
const tbody = document.querySelector("#bookTable tbody");
const filterForm = document.querySelector("#filterForm");
const searchInput = document.querySelector("#searchInput");
const genreSelect = document.querySelector("#genreSelect");
const sortSelect = document.querySelector("#sortSelect");
const availableCheck = document.querySelector("#availableCheck");
const bookCount = document.querySelector("#bookCount");
const emptyState = document.querySelector("#emptyState");
const detailsModal = document.querySelector("#detailsModal");

const conditions = ["Pristine", "Good", "Average", "Poor", "Bad"];
let allBooks = [];

loadBooks();

async function loadBooks() {
  try {
    allBooks = await bookRepo.readAll();
    fillGenreOptions();
    showBooks();
  } catch (err) {
    tbody.innerHTML = "";
    showError(err.message);
  }
}

document.querySelector("#bookTable").addEventListener("click", async (e) => {
  const button = e.target.closest(".details-btn");
  if (!button) return;
  hideAlerts();
  try {
    const book = await bookRepo.read(button.dataset.id);
    document.querySelector("#detailsTitle").textContent = book.title;
    document.querySelector("#detailId").textContent = book.id;
    document.querySelector("#detailIsbn").textContent = book.isbn;
    document.querySelector("#detailAuthors").textContent =
      book.authors.map((a) => a.name).join(", ") || "Unavailable";
    document.querySelector("#detailGenres").textContent =
      book.genres.map((g) => g.name).join(", ") || "Unavailable";
    document.querySelector("#detailReleased").textContent = new Date(
      book.releaseDate,
    ).toLocaleDateString(undefined, { dateStyle: "long" });
    document.querySelector("#detailLocation").textContent =
      `${book.section} · Shelf ${book.shelf}`;
    document.querySelector("#detailCondition").textContent =
      conditions[book.condition] ?? "Unknown";
    document.querySelector("#detailStatus").textContent = book.isCheckedOut
      ? "Checked Out"
      : "Available";
    bootstrap.Modal.getOrCreateInstance(detailsModal).show();
  } catch (err) {
    showError(err.message);
  }
});

// Auto updates when filters change
filterForm.addEventListener("input", showBooks);

// Filtering happens live, so the auto reloading is not needed.
filterForm.addEventListener("submit", (e) => e.preventDefault());

document.querySelector("#bookTable").addEventListener("click", async (e) => {
  const button = e.target.closest(".checkout-btn");
  if (!button) return;
  button.disabled = true;
  hideAlerts();
  try {
    const loan = await loanRepo.checkout(button.dataset.id);
    const book = allBooks.find((b) => b.id === loan.bookId);
    book.isCheckedOut = true;
    showBooks();
    showSuccess(
      `You successfully checked out ${loan.bookTitle}! It is due ${new Date(loan.dueDate).toLocaleDateString()}.`,
    );
  } catch (err) {
    button.disabled = false;
    showError(err.message);
  }
});

function showBooks() {
  const filters = {
    query: searchInput.value.trim().toLowerCase(),
    genreId: genreSelect.value,
    availableOnly: availableCheck.checked,
  };
  const books = sortBooks(
    allBooks.filter((book) => matchesFilters(book, filters)),
  );

  tbody.innerHTML = "";
  books.forEach((book) => addBookRow(book));

  const available = books.filter((book) => !book.isCheckedOut).length;
  bookCount.textContent = `Showing ${books.length} of ${allBooks.length} books (${available} available)`;
  emptyState.classList.toggle("d-none", books.length > 0);
}

function matchesFilters(book, filters) {
  if (filters.availableOnly && book.isCheckedOut) {
    return false;
  }
  if (
    filters.genreId &&
    !book.genres.some((g) => String(g.genreId) === filters.genreId)
  ) {
    return false;
  }

  // Search the title, ISBN, and author names together.
  const searchable = [book.title, book.isbn, ...book.authors.map((a) => a.name)]
    .join(" ")
    .toLowerCase();
  return searchable.includes(filters.query);
}

function sortBooks(books) {
  switch (sortSelect.value) {
    case "newest":
      return books.sort((a, b) => b.releaseDate.localeCompare(a.releaseDate));
    case "oldest":
      return books.sort((a, b) => a.releaseDate.localeCompare(b.releaseDate));
    default:
      return books.sort((a, b) => a.title.localeCompare(b.title));
  }
}

// Adds the genres to the genre dropdown
function fillGenreOptions() {
  const genres = new Map();
  allBooks.forEach((book) =>
    book.genres.forEach((g) => genres.set(g.genreId, g.name)),
  );

  [...genres]
    .sort((a, b) => a[1].localeCompare(b[1]))
    .forEach(([id, name]) => {
      const option = document.createElement("option");
      option.value = id;
      option.textContent = name;
      genreSelect.appendChild(option);
    });
}

// ---------- Helpers ----------
function addBookRow(book) {
  const row = document.createElement("tr");
  row.dataset.id = book.id;
  row.innerHTML = `
    <td class="cell-title">
        <button type="button" class="title-btn details-btn" data-id="${book.id}">${escapeHtml(book.title)}</button>
    </td>
    <td>${escapeHtml(book.authors.map((a) => a.name).join(", ") || "Unavailable")}</td>
    <td class="text-muted">${escapeHtml(book.genres.map((g) => g.name).join(", ") || "Unavailable")}</td>
    <td>${escapeHtml(`${book.section} · Shelf ${book.shelf}`)}</td>
    <td class="text-end">${actionButton(book)}</td>`;
  tbody.appendChild(row);
}

// The Action column also shows availability: a checked-out book gets a
// disabled button, which can't be clicked and has no checkout-btn class.
function actionButton(book) {
  if (book.isCheckedOut) {
    return `<button type="button" class="btn btn-secondary btn-sm text-nowrap" disabled>Checked Out</button>`;
  }
  if (isSignedIn) {
    return `<button type="button" class="btn btn-primary btn-sm text-nowrap checkout-btn" data-id="${book.id}">Check Out</button>`;
  }

  // After logging in, the user is sent back to this page.
  const returnUrl = encodeURIComponent(location.pathname);
  return `<a class="btn btn-outline-primary btn-sm text-nowrap" href="${loginUrl}?ReturnUrl=${returnUrl}">Log in to borrow</a>`;
}

// Escaping data before using innerHTML prevents cross-site scripting (XSS).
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

function showSuccess(message) {
  const alert = document.querySelector("#successAlert");
  alert.textContent = message;
  alert.classList.remove("d-none");
}

function hideAlerts() {
  document.querySelector("#errorAlert").classList.add("d-none");
  document.querySelector("#successAlert").classList.add("d-none");
}
