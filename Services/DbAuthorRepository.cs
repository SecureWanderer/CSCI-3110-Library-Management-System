using CSCI_3110_Library_Management_System.Data;
using CSCI_3110_Library_Management_System.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CSCI_3110_Library_Management_System.Services;

/// <summary>
/// EF Core implementation of IAuthorRepository.
/// </summary>
public class DbAuthorRepository : IAuthorRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Creates the repository.
    /// </summary>
    /// <param name="context">Database context used for every query.</param>
    public DbAuthorRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Saves a new author.
    /// </summary>
    /// <param name="author">The author to save. The database assigns its Id.</param>
    /// <returns>The saved author with its new id.</returns>
    public async Task<Author> CreateAsync(Author author)
    {
        _context.Authors.Add(author);
        await _context.SaveChangesAsync();
        return author;
    }

    /// <summary>
    /// Deletes an author by id. Their book links are removed with them.
    /// </summary>
    /// <param name="id">Id of the author to delete.</param>
    /// <returns>True if an author was deleted, false if none had that id.</returns>
    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _context.Authors.FindAsync(id);
        if (existing == null)
        {
            return false;
        }

        _context.Authors.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Gets every author, with their book links loaded.
    /// </summary>
    public async Task<IEnumerable<Author>> ReadAllAsync()
    {
        return await _context.Authors
            .Include(a => a.BookAuthors)
            .ToListAsync();
    }

    /// <summary>
    /// Gets an author by id, with their book links and books loaded.
    /// </summary>
    /// <param name="id">Id of the author.</param>
    /// <returns>The author, or null if none has that id.</returns>
    public async Task<Author?> ReadAsync(int id)
    {
        return await _context.Authors
            .Include(a => a.BookAuthors)
            .ThenInclude(ba => ba.Book)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    /// <summary>
    /// Copies the first and last name from author onto the
    /// author with id oldId.
    /// </summary>
    /// <param name="oldId">Id of the author to update.</param>
    /// <param name="author">Holds the new values. Its own Id is ignored.</param>
    /// <returns>The updated author, or null if none has that id.</returns>
    public async Task<Author?> UpdateAsync(int oldId, Author author)
    {
        var existing = await _context.Authors.FindAsync(oldId);
        if (existing == null)
        {
            return null;
        }

        existing.FirstName = author.FirstName;
        existing.LastName = author.LastName;
        
        await _context.SaveChangesAsync();
        return existing;
    }
}
