
namespace CSCI_3110_Library_Management_System.Models.DTO;

/// <summary>
/// JSON shape of an author returned by the API, with its books on GetOne.
/// </summary>
public class AuthorDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = String.Empty;
    public string LastName { get; set; } = String.Empty;
    public int BookCount { get; set; }
    public List<AuthorBookDto> Books { get; set; } = [];
}