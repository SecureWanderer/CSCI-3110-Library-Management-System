/* 
    I'm not completely sure this is needed since Users is handled by identity.
    I ended up just adding read only methods since some of them were doing EF calls.
*/
using CSCI_3110_Library_Management_System.Data;
using CSCI_3110_Library_Management_System.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CSCI_3110_Library_Management_System.Services;

public class DbUserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public DbUserRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<IEnumerable<AppUser>> ReadAllAsync()
    {
        return await _context.Users
            .OrderBy(u => u.LastName)
            .ToListAsync();
    }

    public async Task<AppUser?> ReadAsync(string id)
    {
        return await _context.Users
            .Include(u => u.Loans)
            .ThenInclude(l => l.Book)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<IEnumerable<AppUser>> SearchAsync(string? searchTerm)
    {
        var query = _context.Users.AsQueryable();
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim().ToLower();
            query = query.Where(u =>
                u.FirstName.ToLower().Contains(term) ||
                u.LastName.ToLower().Contains(term) ||
                (u.Email != null && u.Email.ToLower().Contains(term)));
        }
        return await query.OrderBy(u => u.LastName).ToListAsync();
    }
}