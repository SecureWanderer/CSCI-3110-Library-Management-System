using CSCI_3110_Library_Management_System.Data;
using CSCI_3110_Library_Management_System.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CSCI_3110_Library_Management_System.Services;

/// <summary>
/// EF Core implementation of ILoanRepository.
/// </summary>
public class DbLoanRepository : ILoanRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Creates the repository.
    /// </summary>
    /// <param name="context">Database context used for every query.</param>
    public DbLoanRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Saves a new loan of the given book to the given user.
    /// </summary>
    /// <param name="loan">The loan, with its checkout and due dates already set.</param>
    /// <param name="bookId">Id of the book being checked out.</param>
    /// <param name="userId">Identity id of the borrower.</param>
    /// <returns>The saved loan, or null if the book or user does not exist.</returns>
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

    /// <summary>
    /// Gets a loan by id, with its book and user loaded.
    /// </summary>
    /// <param name="id">Id of the loan.</param>
    /// <returns>The loan, or null if none has that id.</returns>
    public async Task<Loan?> ReadAsync(int id)
    {
        return await _context.Loans
            .Include(l => l.Book)
            .Include(l => l.User)
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    /// <summary>
    /// Gets every loan, with its book and user loaded.
    /// </summary>
    public async Task<IEnumerable<Loan>> ReadAllAsync()
    {
        return await _context.Loans
            .Include(l => l.Book)
            .Include(l => l.User)
            .ToListAsync();
    }

    /// <summary>
    /// Copies the due date and return date from loan onto the
    /// loan with id oldId.
    /// </summary>
    /// <param name="oldId">Id of the loan to update.</param>
    /// <param name="loan">Holds the new values. Its own Id is ignored.</param>
    /// <returns>The updated loan, or null if none has that id.</returns>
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

    /// <summary>
    /// Deletes a loan by id.
    /// </summary>
    /// <param name="id">Id of the loan to delete.</param>
    /// <returns>True if a loan was deleted, false if none had that id.</returns>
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

    /// <summary>
    /// Checks whether the book has a loan that has not been returned.
    /// </summary>
    /// <param name="bookId">Id of the book to check.</param>
    public async Task<bool> IsCheckedOutAsync(int bookId)
    {
        return await _context.Loans
            .AnyAsync(l => l.BookId == bookId && l.ReturnedAt == null);
    }

    /// <summary>
    /// Counts loans that have not been returned.
    /// </summary>
    public async Task<int> CountOpenAsync()
    {
        return await _context.Loans.CountAsync(l => l.ReturnedAt == null);
    }

    /// <summary>
    /// Counts loans that have not been returned and are past their due date.
    /// </summary>
    public async Task<int> CountOverdueAsync()
    {
        var now = DateTime.UtcNow;
        return await _context.Loans
            .CountAsync(l => l.ReturnedAt == null && l.DueDate < now);
    }
}