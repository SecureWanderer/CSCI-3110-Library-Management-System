using CSCI_3110_Library_Management_System.Data;
using CSCI_3110_Library_Management_System.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CSCI_3110_Library_Management_System.Services;

/// <summary>
///  EF Implementation of IGenreRepository
/// </summary>
public class DbGenreRepository : IGenreRepository
{
    private readonly ApplicationDbContext _context;

    public DbGenreRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Genre> CreateAsync(Genre genre)
    {
        _context.Genres.Add(genre);
        await _context.SaveChangesAsync();
        return genre;
    }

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

    public async Task<IEnumerable<Genre>> ReadAllAsync()
    {
        return await _context.Genres
            .Include(a => a.BookGenres)
            .ToListAsync();
    }

    public async Task<Genre?> ReadAsync(int id)
    {
        return await _context.Genres
            .Include(a => a.BookGenres)
            .ThenInclude(ba => ba.Book)
            .FirstOrDefaultAsync(g => g.Id == id);
    }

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
