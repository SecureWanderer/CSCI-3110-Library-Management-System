using CSCI_3110_Library_Management_System.Models.Entities;

namespace CSCI_3110_Library_Management_System.Services;
/// <summary>
/// Create, read, update, and delete operations for book-author links.
/// </summary>
public interface IBookAuthorRepository
{
    Task<BookAuthor?> CreateAsync(BookAuthor bookAuthor, int bookId, int authorId);
    Task<BookAuthor?> ReadAsync(int id);
    Task<IEnumerable<BookAuthor>> ReadAllAsync();
    Task<BookAuthor?> UpdateAsync(int oldId, BookAuthor bookAuthor);
    Task<bool> DeleteAsync(int id);
}
