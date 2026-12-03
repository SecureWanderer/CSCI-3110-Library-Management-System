using CSCI_3110_Library_Management_System.Models.Entities;

namespace CSCI_3110_Library_Management_System.Services;
/// <summary>
/// Create, read, update, and delete operations for loans.
/// </summary>
public interface ILoanRepository
{
    Task<Loan?> CreateAsync(Loan loan, int bookId, string userId);
    Task<Loan?> ReadAsync(int id);
    /// <summary>Gets every loan.</summary>
    Task<IEnumerable<Loan>> ReadAllAsync();
    Task<Loan?> UpdateAsync(int oldId, Loan loan);
    Task<bool> DeleteAsync(int id);
    Task<bool> IsCheckedOutAsync(int bookId);
    Task<int> CountOpenAsync();
    Task<int> CountOverdueAsync();
}