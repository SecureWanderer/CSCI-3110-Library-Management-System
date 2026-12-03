using CSCI_3110_Library_Management_System.Data;
using CSCI_3110_Library_Management_System.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CSCI_3110_Library_Management_System.Services;

/// <summary>
/// EF Core implementation of IBookAuthorRepository.
/// </summary>
public class DbBookAuthorRepository : IBookAuthorRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Creates the repository.
    /// </summary>
    /// <param name="context">Database context used for every query.</param>
    public DbBookAuthorRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Links the book to the author.
    /// </summary>
    /// <param name="bookAuthor">An empty link object to fill in and save.</param>
    /// <param name="bookId">Id of the book to link.</param>
    /// <param name="authorId">Id of the author to link.</param>
    /// <returns>The saved link, or null if the book or author does not exist
    /// or they are already linked.</returns>
    public async Task<BookAuthor?> CreateAsync(BookAuthor bookAuthor, int bookId, int authorId)
    {
        bool alreadyLinked = await _context.BookAuthors
            .AnyAsync(ba => ba.BookId == bookId && ba.AuthorId == authorId);
        if (alreadyLinked)
        {
            return null;
        }
        var book = await _context.Books.FindAsync(bookId);
        if (book == null)
        {
            return null;
        }
        var author = await _context.Authors.FindAsync(authorId);
        if (author == null)
        {
            return null;
        }
        bookAuthor.BookId = book.Id;
        bookAuthor.Book = book;
        bookAuthor.AuthorId = author.Id;
        bookAuthor.Author = author;

        _context.BookAuthors.Add(bookAuthor);
        await _context.SaveChangesAsync();
        return bookAuthor;
    }

    /// <summary>
    /// Deletes a link by id. The book and author remain.
    /// </summary>
    /// <param name="id">Id of the link to delete.</param>
    /// <returns>True if a link was deleted, false if none had that id.</returns>
    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _context.BookAuthors.FindAsync(id);
        if (existing == null)
        {
            return false;
        }
        _context.BookAuthors.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Gets every book-author link, with its book and author loaded.
    /// </summary>
    public async Task<IEnumerable<BookAuthor>> ReadAllAsync()
    {
        return await _context.BookAuthors
            .Include(ba => ba.Book)
            .Include(ba => ba.Author)
            .ToListAsync();
    }

    /// <summary>
    /// Gets a link by id, with its book and author loaded.
    /// </summary>
    /// <param name="id">Id of the link.</param>
    /// <returns>The link, or null if none has that id.</returns>
    public async Task<BookAuthor?> ReadAsync(int id)
    {
        return await _context.BookAuthors
            .Include(ba => ba.Book)
            .Include(ba => ba.Author)
            .FirstOrDefaultAsync(ba => ba.Id == id);
    }
}
