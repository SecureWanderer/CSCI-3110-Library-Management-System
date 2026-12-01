using CSCI_3110_Library_Management_System.Models.Entities;

namespace CSCI_3110_Library_Management_System.Services;
/// <summary>
/// Create, read, and delete operations for book-genre links. 
/// Skips Update since there is no real data that can be updated.
/// </summary>
public interface IBookGenreRepository
{
    Task<BookGenre?> CreateAsync(BookGenre bookGenre, int bookId, int genreId);
    Task<BookGenre?> ReadAsync(int id);
    Task<IEnumerable<BookGenre>> ReadAllAsync();
    Task<bool> DeleteAsync(int id);
}
