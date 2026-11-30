using CSCI_3110_Library_Management_System.Models.Entities;

namespace CSCI_3110_Library_Management_System.Services;
/// <summary>
/// Read-only queries for users, including name and email search.
///  Other operations are handled by the UserManager
/// </summary>
public interface IUserRepository
{
    Task<AppUser?> ReadAsync(string id);
    Task<IEnumerable<AppUser>> ReadAllAsync();
    Task<IEnumerable<AppUser>> SearchAsync(string? searchTerm);
}