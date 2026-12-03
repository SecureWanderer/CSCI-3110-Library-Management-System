namespace CSCI_3110_Library_Management_System.Models.DTO;

/// <summary>
/// A genre linked to a book, with the link id used to remove it.
/// </summary>
public class BookGenreDto
{
    public int BookGenreId { get; set; }
    public int GenreId { get; set; }
    public string Name { get; set; } = String.Empty;
}