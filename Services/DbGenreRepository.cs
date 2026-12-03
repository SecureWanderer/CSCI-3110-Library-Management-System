using CSCI_3110_Library_Management_System.Data;
using CSCI_3110_Library_Management_System.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CSCI_3110_Library_Management_System.Services;

/// <summary>
/// EF Core implementation of IGenreRepository.
/// </summary>
public class DbGenreRepository : IGenreRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Creates the repository.
    /// </summary>
    /// <param name="context">Database context used for every query.</param>
    public DbGenreRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Saves a new genre.
    /// </summary>
    /// <param name="genre">The genre to save. The database assigns its Id.</param>
    /// <returns>The saved genre with its new id.</returns>
    public async Task<Genre> CreateAsync(Genre genre)
    {
        _context.Genres.Add(genre);
        await _context.SaveChangesAsync();
        return genre;
    }

    /// <summary>
    /// Deletes a genre by id. Its book links are removed with it.
    /// </summary>
    /// <param name="id">Id of the genre to delete.</param>
    /// <returns>True if a genre was deleted, false if none had that id.</returns>
    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _context.Genres.FindAsync(id);
        if (existing == null)
        {
            return false;
        }

        _context.Genres.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Gets every genre, with its book links loaded.
    /// </summary>
    public async Task<IEnumerable<Genre>> ReadAllAsync()
    {
        return await _context.Genres
            .Include(g => g.BookGenres)
            .ToListAsync();
    }

    /// <summary>
    /// Gets a genre by id, with its book links and books loaded.
    /// </summary>
    /// <param name="id">Id of the genre.</param>
    /// <returns>The genre, or null if none has that id.</returns>
    public async Task<Genre?> ReadAsync(int id)
    {
        return await _context.Genres
            .Include(g => g.BookGenres)
            .ThenInclude(bg => bg.Book)
            .FirstOrDefaultAsync(g => g.Id == id);
    }

    /// <summary>
    /// Copies the name from genre onto the
    /// genre with id oldId.
    /// </summary>
    /// <param name="oldId">Id of the genre to update.</param>
    /// <param name="genre">Holds the new values. Its own Id is ignored.</param>
    /// <returns>The updated genre, or null if none has that id.</returns>
    public async Task<Genre?> UpdateAsync(int oldId, Genre genre)
    {
        var existing = await _context.Genres.FindAsync(oldId);
        if (existing == null)
        {
            return null;
        }

        existing.Name = genre.Name;

        await _context.SaveChangesAsync();
        return existing;
    }
}
