using CSCI_3110_Library_Management_System.Data;
using CSCI_3110_Library_Management_System.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CSCI_3110_Library_Management_System.Services;

/// <summary>
///  EF Implementation of IBookAuthorRepository
/// </summary>
public class DbBookAuthorRepository : IBookAuthorRepository
{
    private readonly ApplicationDbContext _context;

    public DbBookAuthorRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<BookAuthor?> CreateAsync(BookAuthor bookAuthor, int bookId, int authorId)
    {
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

    public async Task<IEnumerable<BookAuthor>> ReadAllAsync()
    {
        return await _context.BookAuthors
            .Include(ba => ba.Book)
            .Include(ba => ba.Author)
            .ToListAsync();
    }

    public async Task<BookAuthor?> ReadAsync(int id)
    {
        return await _context.BookAuthors
            .Include(ba => ba.Book)
            .Include(ba => ba.Author)
            .FirstOrDefaultAsync(ba => ba.Id == id);
    }
}
