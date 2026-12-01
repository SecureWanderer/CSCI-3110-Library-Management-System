using CSCI_3110_Library_Management_System.Models.Entities;

namespace CSCI_3110_Library_Management_System.Services;
/// <summary>
/// Create, read, and delete operations for book-author links. 
/// Skips Update since there is no real data that can be updated.
/// </summary>
public interface IBookAuthorRepository
{
    Task<BookAuthor?> CreateAsync(BookAuthor bookAuthor, int bookId, int authorId);
    Task<BookAuthor?> ReadAsync(int id);
    Task<IEnumerable<BookAuthor>> ReadAllAsync();
    Task<bool> DeleteAsync(int id);
}
