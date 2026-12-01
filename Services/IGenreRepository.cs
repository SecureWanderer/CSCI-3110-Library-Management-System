using CSCI_3110_Library_Management_System.Models.Entities;

namespace CSCI_3110_Library_Management_System.Services;
/// <summary>
/// Create, read, update, and delete operations for genres.
/// </summary>
public interface IGenreRepository
{
    Task<Genre> CreateAsync(Genre genre);
    Task<Genre?> ReadAsync(int id);
    Task<IEnumerable<Genre>> ReadAllAsync();
    Task<Genre?> UpdateAsync(int oldId, Genre genre);
    Task<bool> DeleteAsync(int id);
}
