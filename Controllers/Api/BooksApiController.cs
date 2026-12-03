using CSCI_3110_Library_Management_System.Models.DTO;
using CSCI_3110_Library_Management_System.Models.Entities;
using CSCI_3110_Library_Management_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CSCI_3110_Library_Management_System.Controllers.Api;

/// <summary>
/// REST API for books and their author/genre links. Reads are public; changes
/// require the Employee role and a RequestVerificationToken header.
/// </summary>
[ApiController]
[Route("api/books")]
public class BooksApiController : ControllerBase
{
    private readonly IBookRepository _bookRepo;
    private readonly IBookAuthorRepository _bookAuthorRepo;
    private readonly IBookGenreRepository _bookGenreRepo;

    /// <summary>
    /// Creates the controller with the repositories it needs.
    /// </summary>
    /// <param name="bookRepo">Reads and changes books.</param>
    /// <param name="bookAuthorRepo">Adds and removes book-author links.</param>
    /// <param name="bookGenreRepo">Adds and removes book-genre links.</param>
    public BooksApiController(IBookRepository bookRepo,
        IBookAuthorRepository bookAuthorRepo,
        IBookGenreRepository bookGenreRepo)
    {
        _bookRepo = bookRepo;
        _bookAuthorRepo = bookAuthorRepo;
        _bookGenreRepo = bookGenreRepo;
    }

    // GET api/books
    /// <summary>
    /// Returns every book with its authors, genres, and whether it is
    /// currently checked out. Used by the catalog page.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var books = await _bookRepo.ReadAllAsync();

        var result = books.Select(b => new BookDto
        {
            Id = b.Id,
            Isbn = b.Isbn,
            Title = b.Title,
            ReleaseDate = b.ReleaseDate,
            Section = b.Section,
            Shelf = b.Shelf,
            Condition = b.Condition,
            IsCheckedOut = b.Loans.Any(l => l.ReturnedAt == null),
            Authors = b.BookAuthors.Select(ba => new BookAuthorDto
            {
                BookAuthorId = ba.Id,
                AuthorId = ba.AuthorId,
                Name = $"{ba.Author!.FirstName} {ba.Author!.LastName}"
            }).ToList(),
            Genres = b.BookGenres.Select(bg => new BookGenreDto
            {
                BookGenreId = bg.Id,
                GenreId = bg.GenreId,
                Name = bg.Genre!.Name
            }).ToList()
        });

        return Ok(result);
    }

    // GET api/books/5
    /// <summary>
    /// Returns one book with its authors, genres, and checkout status, or 404
    /// if not found.
    /// </summary>
    /// <param name="id">Id of the book.</param>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOne(int id)
    {
        var book = await _bookRepo.ReadAsync(id);
        if (book == null)
        {
            return NotFound();
        }

        var result = new BookDto
        {
            Id = book.Id,
            Isbn = book.Isbn,
            Title = book.Title,
            ReleaseDate = book.ReleaseDate,
            Section = book.Section,
            Shelf = book.Shelf,
            Condition = book.Condition,
            IsCheckedOut = book.Loans.Any(l => l.ReturnedAt == null),
            Authors = book.BookAuthors.Select(ba => new BookAuthorDto
            {
                BookAuthorId = ba.Id,
                AuthorId = ba.AuthorId,
                Name = $"{ba.Author!.FirstName} {ba.Author!.LastName}"
            }).ToList(),
            Genres = book.BookGenres.Select(bg => new BookGenreDto
            {
                BookGenreId = bg.Id,
                GenreId = bg.GenreId,
                Name = bg.Genre!.Name
            }).ToList()
        };

        return Ok(result);
    }

    // POST api/books
    /// <summary>
    /// Creates a book without authors or genres; link those afterward with
    /// the authors and genres endpoints. Returns 201 with the new book.
    /// </summary>
    /// <param name="request">The book's details.</param>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Employee")]
    public async Task<IActionResult> Create([FromBody] BookRequest request)
    {
        // Copy only the fields the client is allowed to set.
        var book = new Book
        {
            Isbn = request.Isbn,
            Title = request.Title,
            ReleaseDate = request.ReleaseDate,
            Section = request.Section,
            Shelf = request.Shelf,
            Condition = request.Condition
        };

        var created = await _bookRepo.CreateAsync(book);

        // A new book has no authors, genres, or loans yet.
        var result = new BookDto
        {
            Id = created.Id,
            Isbn = created.Isbn,
            Title = created.Title,
            ReleaseDate = created.ReleaseDate,
            Section = created.Section,
            Shelf = created.Shelf,
            Condition = created.Condition,
            IsCheckedOut = false
        };

        return CreatedAtAction(nameof(GetOne), new { id = created.Id }, result);
    }

    // PUT api/books/5
    /// <summary>
    /// Replaces a book's details. Its author and genre links are unchanged.
    /// Returns 204, or 404 if not found.
    /// </summary>
    /// <param name="id">Id of the book to update.</param>
    /// <param name="request">The new details.</param>
    [HttpPut("{id:int}")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Employee")]
    public async Task<IActionResult> Update(int id, [FromBody] BookRequest request)
    {
        var book = new Book
        {
            Isbn = request.Isbn,
            Title = request.Title,
            ReleaseDate = request.ReleaseDate,
            Section = request.Section,
            Shelf = request.Shelf,
            Condition = request.Condition
        };

        if (await _bookRepo.UpdateAsync(id, book) == null)
        {
            return NotFound();
        }
        return NoContent();
    }

    // DELETE api/books/5
    /// <summary>
    /// Deletes a book. Returns 204, or 404 if not found. Also deletes the
    /// book's loans and its author/genre links (cascade).
    /// </summary>
    /// <param name="id">Id of the book to delete.</param>
    [HttpDelete("{id:int}")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Employee")]
    public async Task<IActionResult> Delete(int id)
    {
        if (await _bookRepo.ReadAsync(id) == null)
        {
            return NotFound();
        }

        await _bookRepo.DeleteAsync(id);
        return NoContent();
    }

    // POST api/books/5/authors/3
    /// <summary>
    /// Links an author to a book. Returns the new link, or 400 if either does
    /// not exist or they are already linked.
    /// </summary>
    /// <param name="bookId">Id of the book.</param>
    /// <param name="authorId">Id of the author to add.</param>
    [HttpPost("{bookId:int}/authors/{authorId:int}")]
    [Authorize(Roles = "Employee")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAuthor(int bookId, int authorId)
    {
        var link = await _bookAuthorRepo.CreateAsync(new BookAuthor(), bookId, authorId);
        if (link == null)
        {
            return BadRequest("The book or author does not exist, or they are already linked.");
        }

        // CreateAsync sets link.Author, so the name is available here.
        var result = new BookAuthorDto
        {
            BookAuthorId = link.Id,
            AuthorId = link.AuthorId,
            Name = $"{link.Author!.FirstName} {link.Author!.LastName}"
        };
        return Ok(result);
    }

    // DELETE api/books/5/authors/12  (12 is the BookAuthorId)
    /// <summary>
    /// Removes an author link from a book. The author itself is kept.
    /// Returns 204, or 404 if the link does not exist or belongs to another book.
    /// </summary>
    /// <param name="bookId">Id of the book.</param>
    /// <param name="bookAuthorId">Id of the book-author link, not the author.</param>
    [HttpDelete("{bookId:int}/authors/{bookAuthorId:int}")]
    [Authorize(Roles = "Employee")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveAuthor(int bookId, int bookAuthorId)
    {
        var link = await _bookAuthorRepo.ReadAsync(bookAuthorId);
        if (link == null || link.BookId != bookId)
        {
            return NotFound();
        }

        await _bookAuthorRepo.DeleteAsync(bookAuthorId);
        return NoContent();
    }

    // POST api/books/5/genres/2
    /// <summary>
    /// Links a genre to a book. Returns the new link, or 400 if either does
    /// not exist or they are already linked.
    /// </summary>
    /// <param name="bookId">Id of the book.</param>
    /// <param name="genreId">Id of the genre to add.</param>
    [HttpPost("{bookId:int}/genres/{genreId:int}")]
    [Authorize(Roles = "Employee")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddGenre(int bookId, int genreId)
    {
        var link = await _bookGenreRepo.CreateAsync(new BookGenre(), bookId, genreId);
        if (link == null)
        {
            return BadRequest("The book or genre does not exist, or they are already linked.");
        }

        // CreateAsync sets link.Genre, so the name is available here.
        var result = new BookGenreDto
        {
            BookGenreId = link.Id,
            GenreId = link.GenreId,
            Name = link.Genre!.Name
        };
        return Ok(result);
    }

    // DELETE api/books/5/genres/8  (8 is the BookGenreId)
    /// <summary>
    /// Removes a genre link from a book. The genre itself is kept.
    /// Returns 204, or 404 if the link does not exist or belongs to another book.
    /// </summary>
    /// <param name="bookId">Id of the book.</param>
    /// <param name="bookGenreId">Id of the book-genre link, not the genre.</param>
    [HttpDelete("{bookId:int}/genres/{bookGenreId:int}")]
    [Authorize(Roles = "Employee")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveGenre(int bookId, int bookGenreId)
    {
        var link = await _bookGenreRepo.ReadAsync(bookGenreId);
        if (link == null || link.BookId != bookId)
        {
            return NotFound();
        }

        await _bookGenreRepo.DeleteAsync(bookGenreId);
        return NoContent();
    }

}