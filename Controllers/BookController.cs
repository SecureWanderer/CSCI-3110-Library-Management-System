using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CSCI_3110_Library_Management_System.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using CSCI_3110_Library_Management_System.Models.Entities;
using CSCI_3110_Library_Management_System.Services;
using Microsoft.AspNetCore.Authorization;

namespace CSCI_3110_Library_Management_System.Controllers;

/// <summary>
/// Employee-only pages for managing the book collection: adding, editing,
/// viewing, and removing books, plus a list of books currently checked out.
/// </summary>
[Authorize(Roles = "Employee")]
public class BookController : Controller
{
    private readonly ILoanRepository _loanRepo;
    private readonly IBookRepository _bookRepo;
    private readonly IAuthorRepository _authorRepo;
    private readonly IGenreRepository _genreRepo;
    private readonly IBookAuthorRepository _bookAuthorRepo;
    private readonly IBookGenreRepository _bookGenreRepo;

    /// <summary>
    /// Creates the controller with the repositories it needs.
    /// </summary>
    /// <param name="bookRepo">Reads and changes books.</param>
    /// <param name="authorRepo">Reads authors and creates new ones when a book lists an unknown author.</param>
    /// <param name="genreRepo">Reads genres for the genre list and validation.</param>
    /// <param name="bookAuthorRepo">Links books to authors.</param>
    /// <param name="bookGenreRepo">Links books to genres.</param>
    /// <param name="loanRepo">Reads loans for the checked-out list.</param>
    public BookController(
        IBookRepository bookRepo,
        IAuthorRepository authorRepo,
        IGenreRepository genreRepo,
        IBookAuthorRepository bookAuthorRepo,
        IBookGenreRepository bookGenreRepo,
        ILoanRepository loanRepo)
    {
        _bookRepo = bookRepo;
        _authorRepo = authorRepo;
        _genreRepo = genreRepo;
        _bookAuthorRepo = bookAuthorRepo;
        _bookGenreRepo = bookGenreRepo;
        _loanRepo = loanRepo;
    }

    /// <summary>
    /// Shows the book management menu, with links to each book page.
    /// </summary>
    public IActionResult Index()
    {
        return View();
    }

    /// <summary>
    /// Shows the Add Book form with the genre list filled in.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Add()
    {
        var model = new AddBookViewModel();

        // Fill the genre list with the existing genres.
        await PopulateDropdowns(model);

        return View(model);
    }

    /// <summary>
    /// Fills the model's genre list with every genre, for the Add and Edit forms.
    /// </summary>
    /// <param name="model">The form model to fill.</param>
    private async Task PopulateDropdowns(AddBookViewModel model)
    {
        var genres = await _genreRepo.ReadAllAsync();

        model.Genres = genres.Select(g => new SelectListItem
        {
            Value = g.Id.ToString(),
            Text = g.Name
        });
    }

    /// <summary>
    /// Creates a book from the Add form. Each listed author is matched to an
    /// existing author by name (ignoring case) or created if new, then linked
    /// to the book along with the selected genres.
    /// </summary>
    /// <param name="model">The submitted form. AuthorNames is a comma-separated
    /// list of "First Last" names.</param>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(AddBookViewModel model)
    {
        // Validate author names before making database changes.
        // Split the list on commas, trim each name, and drop blanks and duplicates.
        var authorNames = model.AuthorNames
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(name => name.Trim())
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        foreach (var name in authorNames)
        {
            var parts = name.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 2)
            {
                ModelState.AddModelError(
                    nameof(model.AuthorNames),
                    $"Please enter a first and last name for {name}.");
            }
        }

        // Validate that the selected genres exist.
        var availableGenres = await _genreRepo.ReadAllAsync();

        if (model.GenreIds.Except(availableGenres.Select(g => g.Id)).Any())
        {
            ModelState.AddModelError(
                nameof(model.GenreIds),
                "One or more selected genres do not exist.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateDropdowns(model);
            return View(model);
        }

        // Create the book
        var book = new Book
        {
            Isbn = model.Isbn,
            Title = model.Title,
            ReleaseDate = model.ReleaseDate,
            Section = model.Section,
            Shelf = model.Shelf,
            Condition = model.Condition
        };

        var createdBook = await _bookRepo.CreateAsync(book);

        // Retrieve existing authors
        var existingAuthors = await _authorRepo.ReadAllAsync();

        foreach (var authorName in authorNames)
        {
            var nameParts = authorName.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries);

            // The first word is the first name; the rest is the last name.
            var firstName = nameParts[0];
            var lastName = string.Join(" ", nameParts.Skip(1));

            // Check whether author already exists
            var author = existingAuthors.FirstOrDefault(a =>
                a.FirstName.Equals(firstName, StringComparison.OrdinalIgnoreCase) &&
                a.LastName.Equals(lastName, StringComparison.OrdinalIgnoreCase));

            // Create author if they don't exist
            if (author == null)
            {
                author = await _authorRepo.CreateAsync(new Author
                {
                    FirstName = firstName,
                    LastName = lastName
                });

                // Remember the new author so a repeat name is not created twice.
                existingAuthors = existingAuthors.Append(author).ToList();
            }

            // Connect author to book
            await _bookAuthorRepo.CreateAsync(
                new BookAuthor(),
                createdBook.Id,
                author.Id);
        }

        // Connect selected genres
        foreach (var genreId in model.GenreIds.Distinct())
        {
            await _bookGenreRepo.CreateAsync(
                new BookGenre(),
                createdBook.Id,
                genreId);
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Shows the lookup page where an employee enters the ID of a book to edit.
    /// </summary>
    [HttpGet]
    public IActionResult Update()
    {
        return View();
    }

    /// <summary>
    /// Shows the Edit form filled in with the book's current details, authors,
    /// and genres.
    /// </summary>
    /// <param name="id">Id of the book to edit.</param>
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var book = await _bookRepo.ReadAsync(id);

        if (book == null)
        {
            return NotFound();
        }

        var model = new AddBookViewModel
        {
            BookId = book.Id,
            Isbn = book.Isbn,
            Title = book.Title,
            ReleaseDate = book.ReleaseDate,
            Section = book.Section,
            Shelf = book.Shelf,
            Condition = book.Condition,

            // Rebuild the comma-separated author list the form expects.
            AuthorNames = string.Join(", ",
                book.BookAuthors.Select(ba =>
                    $"{ba.Author!.FirstName} {ba.Author.LastName}")),

            GenreIds = book.BookGenres
                .Select(bg => bg.GenreId)
                .ToList()
        };

        await PopulateDropdowns(model);

        return View(model);
    }

    /// <summary>
    /// Saves changes from the Edit form. The book's details are updated, and
    /// its author and genre links are replaced with the submitted ones. New
    /// author names are created as authors.
    /// </summary>
    /// <param name="model">The submitted form. BookId picks the book to update,
    /// and AuthorNames is a comma-separated list of "First Last" names.</param>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AddBookViewModel model)
    {
        // Validate author names before making database changes.
        // Split the list on commas, trim each name, and drop blanks and duplicates.
        var authorNames = model.AuthorNames
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(name => name.Trim())
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        foreach (var name in authorNames)
        {
            var parts = name.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 2)
            {
                ModelState.AddModelError(
                    nameof(model.AuthorNames),
                    $"Enter a first and last name for '{name}'.");
            }
        }

        // Validate that the selected genres exist.
        var availableGenres = await _genreRepo.ReadAllAsync();

        if (model.GenreIds.Except(availableGenres.Select(g => g.Id)).Any())
        {
            ModelState.AddModelError(
                nameof(model.GenreIds),
                "One or more selected genres do not exist.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateDropdowns(model);
            return View(model);
        }

        var book = await _bookRepo.ReadAsync(model.BookId);

        if (book == null)
        {
            return NotFound();
        }

        // Update basic book information.
        var updatedBook = new Book
        {
            Isbn = model.Isbn,
            Title = model.Title,
            ReleaseDate = model.ReleaseDate,
            Section = model.Section,
            Shelf = model.Shelf,
            Condition = model.Condition
        };

        await _bookRepo.UpdateAsync(model.BookId, updatedBook);

        // Remove existing author relationships.
        foreach (var link in book.BookAuthors.ToList())
        {
            await _bookAuthorRepo.DeleteAsync(link.Id);
        }

        // Retrieve existing authors.
        var existingAuthors = await _authorRepo.ReadAllAsync();

        // Add new author relationships.
        foreach (var authorName in authorNames)
        {
            var parts = authorName.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries);

            // The first word is the first name; the rest is the last name.
            var firstName = parts[0];
            var lastName = string.Join(" ", parts.Skip(1));

            // Reuse a matching author, or create one if none exists.
            var author = existingAuthors.FirstOrDefault(a =>
                a.FirstName.Equals(
                    firstName, StringComparison.OrdinalIgnoreCase) &&
                a.LastName.Equals(
                    lastName, StringComparison.OrdinalIgnoreCase));

            if (author == null)
            {
                author = await _authorRepo.CreateAsync(new Author
                {
                    FirstName = firstName,
                    LastName = lastName
                });

                existingAuthors = existingAuthors.Append(author).ToList();
            }

            await _bookAuthorRepo.CreateAsync(
                new BookAuthor(),
                model.BookId,
                author.Id);
        }

        // Remove existing genre relationships.
        foreach (var link in book.BookGenres.ToList())
        {
            await _bookGenreRepo.DeleteAsync(link.Id);
        }

        // Add the newly selected genres.
        foreach (var genreId in model.GenreIds.Distinct())
        {
            await _bookGenreRepo.CreateAsync(
                new BookGenre(),
                model.BookId,
                genreId);
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Shows the lookup page where an employee enters the ID of a book to view.
    /// </summary>
    [HttpGet]
    public IActionResult Details()
    {
        return View();
    }

    /// <summary>
    /// Shows a book's full details. If no book has the ID, returns to the
    /// lookup page with an error message.
    /// </summary>
    /// <param name="id">Id of the book to show.</param>
    [HttpGet]
    public async Task<IActionResult> ShowDetails(int id)
    {
        var book = await _bookRepo.ReadAsync(id);

        if (book == null)
        {
            TempData["ErrorMessage"] = $"No book exists with ID {id}.";
            return RedirectToAction(nameof(Details));
        }

        return View(book);
    }

    /// <summary>
    /// Shows the lookup page where an employee enters the ID of a book to remove.
    /// </summary>
    [HttpGet]
    public IActionResult Remove()
    {
        return View();
    }

    /// <summary>
    /// Shows the book so the employee can confirm removing it. If no book has
    /// the ID, returns to the lookup page with an error message.
    /// </summary>
    /// <param name="id">Id of the book to remove.</param>
    [HttpGet]
    public async Task<IActionResult> ConfirmRemove(int id)
    {
        var book = await _bookRepo.ReadAsync(id);

        if (book == null)
        {
            TempData["ErrorMessage"] = $"No book exists with ID {id}.";
            return RedirectToAction(nameof(Remove));
        }

        return View(book);
    }

    /// <summary>
    /// Deletes the book, then returns to the lookup page with a success or
    /// error message. The book's loans and author/genre links are deleted
    /// with it (cascade).
    /// </summary>
    /// <param name="id">Id of the book to delete.</param>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _bookRepo.ReadAsync(id);

        if (book == null)
        {
            TempData["ErrorMessage"] = $"No book exists with ID {id}.";
            return RedirectToAction(nameof(Remove));
        }

        await _bookRepo.DeleteAsync(id);

        TempData["SuccessMessage"] = $"Book '{book.Title}' was successfully removed.";

        return RedirectToAction(nameof(Remove));
    }

    /// <summary>
    /// Lists every loan that has not been returned, soonest due date first.
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Employee")]
    public async Task<IActionResult> CheckedOut()
    {
        var loans = await _loanRepo.ReadAllAsync();

        var checkedOutLoans = loans
            .Where(l => l.ReturnedAt == null)
            .OrderBy(l => l.DueDate)
            .ToList();

        return View(checkedOutLoans);
    }

}
