namespace CSCI_3110_Library_Management_System.Models.DTO;

/// <summary>
/// A book linked to a genre, with the link id used to remove it.
/// </summary>
public class GenreBookDto
{
    public int BookGenreId { get; set; }
    public int BookId { get; set; }
    public string Title { get; set; } = String.Empty;
}