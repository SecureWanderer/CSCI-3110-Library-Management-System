using CSCI_3110_Library_Management_System.Models.Entities;

namespace CSCI_3110_Library_Management_System.Services;
/// <summary>
/// Create, read, update, and delete operations for authors.
/// </summary>
public interface IAuthorRepository
{
    Task<Author> CreateAsync(Author author);
    Task<Author?> ReadAsync(int id);
    Task<IEnumerable<Author>> ReadAllAsync();
    Task<Author?> UpdateAsync(int oldId, Author author);
    Task<bool> DeleteAsync(int id);
}
