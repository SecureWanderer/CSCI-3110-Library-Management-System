using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CSCI_3110_Library_Management_System.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using CSCI_3110_Library_Management_System.Models.Entities;
using CSCI_3110_Library_Management_System.Models.ViewModels;
using CSCI_3110_Library_Management_System.Services;
using Microsoft.AspNetCore.Authorization;

namespace CSCI_3110_Library_Management_System.Controllers;

public class BookController : Controller
{
    private readonly ILoanRepository _loanRepo;
    private readonly IBookRepository _bookRepo;
    private readonly IAuthorRepository _authorRepo;
    private readonly IGenreRepository _genreRepo;
    private readonly IBookAuthorRepository _bookAuthorRepo;
    private readonly IBookGenreRepository _bookGenreRepo;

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

    
    
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Add() // Displays the Add Books page
    {
        var model = new AddBookViewModel();

        await PopulateDropdowns(model); // Gets existing genres for genre drop down

        return View(model);
    }

    private async Task PopulateDropdowns(AddBookViewModel model)
    {
        var genres = await _genreRepo.ReadAllAsync();

        model.Genres = genres.Select(g => new SelectListItem
        {
            Value = g.Id.ToString(),
            Text = g.Name
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(AddBookViewModel model)
    {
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

        // Split author names
        var authorNames = model.AuthorNames
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(name => name.Trim())
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Distinct(StringComparer.OrdinalIgnoreCase);

        // Retrieve existing authors
        var existingAuthors = await _authorRepo.ReadAllAsync();

        foreach (var authorName in authorNames)
        {
            var nameParts = authorName.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries);

            if (nameParts.Length < 2)
            {
                ModelState.AddModelError(
                    nameof(model.AuthorNames),
                    $"Please enter a first and last name for {authorName}.");

                await PopulateDropdowns(model);
                return View(model);
            }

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

    [HttpGet]
    public IActionResult Update()
    {
        return View();
    }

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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AddBookViewModel model)
    {
        // Validate author names before making database changes.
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

            var firstName = parts[0];
            var lastName = string.Join(" ", parts.Skip(1));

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

    [HttpGet]
    public IActionResult Details()
    {
        return View();
    }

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

    [HttpGet]
    public IActionResult Remove()
    {
        return View();
    }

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

    [HttpPost]
    public IActionResult Overdue()
    {
        return View();
    }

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
