using CSCI_3110_Library_Management_System.Models.Entities;

namespace CSCI_3110_Library_Management_System.Services;
/// <summary>
/// Create, read, update, and delete operations for books.
/// </summary>
public interface IBookRepository
{
    Task<Book> CreateAsync(Book book);
    Task<Book?> ReadAsync(int id);
    Task<IEnumerable<Book>> ReadAllAsync();
    Task<Book?> UpdateAsync(int oldId, Book book);
    Task<bool> DeleteAsync(int id);
}
