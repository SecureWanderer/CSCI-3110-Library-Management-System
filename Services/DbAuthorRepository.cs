using CSCI_3110_Library_Management_System.Data;
using CSCI_3110_Library_Management_System.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CSCI_3110_Library_Management_System.Services;

/// <summary>
///  EF Implementation of IAuthorRepository
/// </summary>
public class DbAuthorRepository : IAuthorRepository
{
    private readonly ApplicationDbContext _context;

    public DbAuthorRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Author> CreateAsync(Author author)
    {
        _context.Authors.Add(author);
        await _context.SaveChangesAsync();
        return author;
    }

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

    public async Task<IEnumerable<Author>> ReadAllAsync()
    {
        return await _context.Authors
            .Include(a => a.BookAuthors)
            .ToListAsync();
    }

    public async Task<Author?> ReadAsync(int id)
    {
        return await _context.Authors
            .Include(a => a.BookAuthors)
            .ThenInclude(ba => ba.Book)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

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
