/* 
    I'm not completely sure this is needed since Users is technically handled by identity.
    I ended up just adding read only methods since some of them were doing EF calls.
*/

using CSCI_3110_Library_Management_System.Models.Entities;

namespace CSCI_3110_Library_Management_System.Services;
public interface IUserRepository
{
    Task<AppUser?> ReadAsync(string id);
    Task<IEnumerable<AppUser>> ReadAllAsync();
    Task<IEnumerable<AppUser>> SearchAsync(string? searchTerm);
}