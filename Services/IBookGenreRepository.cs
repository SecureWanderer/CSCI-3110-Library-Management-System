using CSCI_3110_Library_Management_System.Models.Entities;

namespace CSCI_3110_Library_Management_System.Services;
/// <summary>
/// Create, read, update, and delete operations for book-genre links.
/// </summary>
public interface IBookGenreRepository
{
    Task<BookGenre?> CreateAsync(BookGenre bookGenre, int bookId, int genreId);
    Task<BookGenre?> ReadAsync(int id);
    Task<IEnumerable<BookGenre>> ReadAllAsync();
    Task<BookGenre?> UpdateAsync(int oldId, BookGenre bookGenre);
    Task<bool> DeleteAsync(int id);
}
