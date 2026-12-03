namespace CSCI_3110_Library_Management_System.Models.DTO;

/// <summary>
/// A book linked to an author, with the link id used to remove it.
/// </summary>
public class AuthorBookDto
{
    public int BookAuthorId { get; set; }
    public int BookId { get; set; }
    public string Title { get; set; } = String.Empty;
}