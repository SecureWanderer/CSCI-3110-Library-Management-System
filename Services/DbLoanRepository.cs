using CSCI_3110_Library_Management_System.Data;
using CSCI_3110_Library_Management_System.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CSCI_3110_Library_Management_System.Services;

public class DbLoanRepository : ILoanRepository
{
    private readonly ApplicationDbContext _context;

    public DbLoanRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Loan?> CreateAsync(Loan loan, int bookId, string userId)
    {
        var book = await _context.Books.FindAsync(bookId);
        if (book is null)
        {
            return null;
        }

        var user = await _context.Users.FindAsync(userId);
        if (user is null)
        {
            return null;
        }

        loan.BookId = book.Id;
        loan.Book = book;
        loan.UserId = user.Id;
        loan.User = user;

        _context.Loans.Add(loan);
        await _context.SaveChangesAsync();
        return loan;
    }

    public async Task<Loan?> ReadAsync(int id)
    {
        return await _context.Loans
            .Include(l => l.Book)
            .Include(l => l.User)
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<IEnumerable<Loan>> ReadAllAsync()
    {
        return await _context.Loans
            .Include(l => l.Book)
            .Include(l => l.User)
            .ToListAsync();
    }

    public async Task<Loan?> UpdateAsync(int oldId, Loan loan)
    {
        var existing = await _context.Loans.FindAsync(oldId);
        if (existing == null)
        {
            return null;
        }

        existing.DueDate = loan.DueDate;
        existing.ReturnedAt = loan.ReturnedAt;
        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _context.Loans.FindAsync(id);
        if (existing == null)
        {
            return false;
        }

        _context.Loans.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}