using CSCI_3110_Library_Management_System.Data;
using CSCI_3110_Library_Management_System.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CSCI_3110_Library_Management_System.Services;

/// <summary>
/// EF Core implementation of IBookGenreRepository.
/// </summary>
public class DbBookGenreRepository : IBookGenreRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Creates the repository.
    /// </summary>
    /// <param name="context">Database context used for every query.</param>
    public DbBookGenreRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Links the book to the genre.
    /// </summary>
    /// <param name="bookGenre">An empty link object to fill in and save.</param>
    /// <param name="bookId">Id of the book to link.</param>
    /// <param name="genreId">Id of the genre to link.</param>
    /// <returns>The saved link, or null if the book or genre does not exist
    /// or they are already linked.</returns>
    public async Task<BookGenre?> CreateAsync(BookGenre bookGenre, int bookId, int genreId)
    {
        bool alreadyLinked = await _context.BookGenres
            .AnyAsync(bg => bg.BookId == bookId && bg.GenreId == genreId);
        if (alreadyLinked)
        {
            return null;
        }
        var book = await _context.Books.FindAsync(bookId);
        if (book == null)
        {
            return null;
        }
        var genre = await _context.Genres.FindAsync(genreId);
        if (genre == null)
        {
            return null;
        }
        bookGenre.BookId = book.Id;
        bookGenre.Book = book;
        bookGenre.GenreId = genre.Id;
        bookGenre.Genre = genre;

        _context.BookGenres.Add(bookGenre);
        await _context.SaveChangesAsync();
        return bookGenre;
    }

    /// <summary>
    /// Deletes a link by id. The book and genre remain.
    /// </summary>
    /// <param name="id">Id of the link to delete.</param>
    /// <returns>True if a link was deleted, false if none had that id.</returns>
    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _context.BookGenres.FindAsync(id);
        if (existing == null)
        {
            return false;
        }
        _context.BookGenres.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Gets every book-genre link, with its book and genre loaded.
    /// </summary>
    public async Task<IEnumerable<BookGenre>> ReadAllAsync()
    {
        return await _context.BookGenres
            .Include(bg => bg.Book)
            .Include(bg => bg.Genre)
            .ToListAsync();
    }

    /// <summary>
    /// Gets a link by id, with its book and genre loaded.
    /// </summary>
    /// <param name="id">Id of the link.</param>
    /// <returns>The link, or null if none has that id.</returns>
    public async Task<BookGenre?> ReadAsync(int id)
    {
        return await _context.BookGenres
            .Include(bg => bg.Book)
            .Include(bg => bg.Genre)
            .FirstOrDefaultAsync(bg => bg.Id == id);
    }
}
