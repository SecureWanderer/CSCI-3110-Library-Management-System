using CSCI_3110_Library_Management_System.Data;
using CSCI_3110_Library_Management_System.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CSCI_3110_Library_Management_System.Services;

/// <summary>
/// EF Core implementation of IBookRepository.
/// </summary>
public class DbBookRepository : IBookRepository
{
    private readonly ApplicationDbContext _context;

    public DbBookRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Saves a new book.
    /// </summary>
    /// <returns>The saved book with its new id.</returns>
    public async Task<Book> CreateAsync(Book book)
    {
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        return book;
    }

    /// <summary>
    /// Deletes a book by id. Its loans and author/genre links are removed with it.
    /// </summary>
    /// <returns>True if a book was deleted, false if none had that id.</returns>
    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _context.Books.FindAsync(id);
        if (existing == null)
        {
            return false;
        }

        _context.Books.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Gets every book, with its authors, genres, and loans loaded.
    /// </summary>
    public async Task<IEnumerable<Book>> ReadAllAsync()
    {
        return await _context.Books
            .Include(b => b.BookAuthors)
            .ThenInclude(ba => ba.Author)
            .Include(b => b.BookGenres)
            .ThenInclude(bg => bg.Genre)
            .Include(b => b.Loans)
            .ToListAsync();
    }

    /// <summary>
    /// Gets a book by id, with its authors, genres, and loans loaded.
    /// </summary>
    /// <returns>The book, or null if none has that id.</returns>
    public async Task<Book?> ReadAsync(int id)
    {
        return await _context.Books
            .Include(b => b.BookAuthors)
            .ThenInclude(ba => ba.Author)
            .Include(b => b.BookGenres)
            .ThenInclude(bg => bg.Genre)
            .Include(b => b.Loans)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    /// <summary>
    /// Copies the editable fields from book onto the
    /// book with id oldId.
    /// </summary>
    /// <returns>The updated book, or null if none has that id.</returns>
    public async Task<Book?> UpdateAsync(int oldId, Book book)
    {
        var existing = await _context.Books.FindAsync(oldId);
        if (existing == null)
        {
            return null;
        }

        existing.Condition = book.Condition;
        existing.Isbn = book.Isbn;
        existing.ReleaseDate = book.ReleaseDate;
        existing.Section = book.Section;
        existing.Shelf = book.Shelf;
        existing.Title = book.Title;

        await _context.SaveChangesAsync();
        return existing;
    }
}
