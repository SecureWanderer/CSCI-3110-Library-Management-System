using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CSCI_3110_Library_Management_System.Models;

namespace CSCI_3110_Library_Management_System.Controllers;

public class BookController : Controller
{

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Add()
    {
        ViewBag.Genres = _context.Genres.ToList(); // not implemented; List of genres usted for options in genre dropdown
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Add(CreateBookViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Genres = _context.Genres.ToList();
            return View(model);
        }

        var books = new List<Book>();

        for (int i = 0; i < model.Quantity; i++)
        {
            var book = new Book
            {
                Isbn = model.Isbn,
                Title = model.Title,
                ReleaseDate = model.ReleaseDate,
                Section = model.Section,
                Shelf = model.Shelf,
                Condition = model.Condition,

                BookGenres = model.GenreIds.Select(genreId =>
                    new BookGenre
                    {
                        GenreId = genreId
                    }).ToList()
            };

            books.Add(book);
        }

        _context.Books.AddRange(books);

        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }

    public IActionResult Details() // Displays the page for users to enter a Book's ID
    {
        return View(new BookDetailsViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Details(SearchBookViewModel model) // 
    {
        if (!model.Id.HasValue)
        {
            ModelState.AddModelError("Id", "Please enter a book ID.");
            return View(model);
        }

        model.Book = await _context.Books
            .Include(b => b.BookAuthors)
                .ThenInclude(ba => ba.Author)
            .Include(b => b.BookGenres)
                .ThenInclude(bg => bg.Genre)
            .FirstOrDefaultAsync(b => b.Id == model.Id.Value);

        if (model.Book == null)
        {
            ModelState.AddModelError("Id", "No book was found with that ID.");
        }

        return View(model);
    }

    public IActionResult Update()
    {
        var model = new UpdateBookViewModel
        {
            AvailableGenres = _context.Genres.ToList(),
            AvailableAuthors = _context.Authors.ToList()
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> LoadBook(int id)
    {
        var book = await _context.Books
            .Include(b => b.BookGenres)
            .Include(b => b.BookAuthors)
            .FirstOrDefaultAsync(b => b.Id == id);

        var model = new UpdateBookViewModel
        {
            AvailableGenres = await _context.Genres.ToListAsync(),
            AvailableAuthors = await _context.Authors.ToListAsync()
        };

        if (book == null)
        {
            ModelState.AddModelError("", "Book not found.");
            return View("Update", model);
        }

        model.Id = book.Id;
        model.Isbn = book.Isbn;
        model.Title = book.Title;
        model.ReleaseDate = book.ReleaseDate;
        model.Section = book.Section;
        model.Shelf = book.Shelf;
        model.Condition = book.Condition;

        model.GenreIds = book.BookGenres
            .Select(bg => bg.GenreId).ToList();

        model.AuthorIds = book.BookAuthors
            .Select(ba => ba.AuthorId).ToList();

        return View("Update", model);
    }

    // Save updated book information
    [HttpPost]
    public async Task<IActionResult> Update(UpdateBookViewModel model)
    {
        model.AvailableGenres = await _context.Genres.ToListAsync();
        model.AvailableAuthors = await _context.Authors.ToListAsync();

        if (!ModelState.IsValid)
            return View(model);

        var book = await _context.Books
            .Include(b => b.BookGenres)
            .Include(b => b.BookAuthors)
            .FirstOrDefaultAsync(b => b.Id == model.Id);

        if (book == null)
        {
            ModelState.AddModelError("", "Book not found.");
            return View(model);
        }

        // Update book properties (ID remains unchanged)
        book.Isbn = model.Isbn;
        book.Title = model.Title;
        book.ReleaseDate = model.ReleaseDate;
        book.Section = model.Section;
        book.Shelf = model.Shelf;
        book.Condition = model.Condition;

        // Update genres
        book.BookGenres.Clear();

        foreach (var genreId in model.GenreIds.Distinct())
        {
            book.BookGenres.Add(new BookGenre
            {
                GenreId = genreId
            });
        }

        // Update authors
        book.BookAuthors.Clear();

        foreach (var authorId in model.AuthorIds.Distinct())
        {
            book.BookAuthors.Add(new BookAuthor
            {
                AuthorId = authorId
            });
        }

        await _context.SaveChangesAsync();

        TempData["Success"] = "Book successfully updated.";

        return RedirectToAction("Search");
    }

    public IActionResult Status(int id)
    {
        return View();
    }   

    public IActionResult Remove()
    {
        return View(new RemoveBookViewModel());
    }

    // Find book by ID
    [HttpPost]
    public async Task<IActionResult> LoadBookForDelete(int id)
    {
        var book = await _context.Books
            .Include(b => b.BookGenres)
                .ThenInclude(bg => bg.Genre)
            .Include(b => b.BookAuthors)
                .ThenInclude(ba => ba.Author)
            .FirstOrDefaultAsync(b => b.Id == id);

        var model = new RemoveBookViewModel
        {
            Id = id,
            Book = book
        };

        if (book == null)
        {
            ModelState.AddModelError("", "No book was found with that ID.");
        }

        return View("Remove", model);
    }

    // Confirm and delete book
    [HttpPost]
    public async Task<IActionResult> ConfirmDelete(int id)
    {
        var book = await _context.Books
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null)
        {
            TempData["Error"] = "Book not found or already deleted.";
            return RedirectToAction("Remove");
        }

        _context.Books.Remove(book);

        await _context.SaveChangesAsync();

        TempData["Success"] = "Book successfully deleted.";

        return RedirectToAction("Remove");
    }

    [HttpPost]
    public IActionResult Overdue()
    {
        return View();
    }

    public IActionResult CheckedOut()
    {
        return View();
    }

}
