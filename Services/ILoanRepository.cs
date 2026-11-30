using CSCI_3110_Library_Management_System.Models.Entities;

namespace CSCI_3110_Library_Management_System.Services;
public interface ILoanRepository
{
    Task<Loan?> CreateAsync(Loan loan, int bookId, string userId);
    Task<Loan?> ReadAsync(int id);
    Task<IEnumerable<Loan>> ReadAllAsync();
    Task<Loan?> UpdateAsync(int oldId, Loan loan);
    Task<bool> DeleteAsync(int id);
}