namespace CSCI_3110_Library_Management_System.Models.DTO;

/// <summary>
/// An author linked to a book, with the link id used to remove it.
/// </summary>
public class BookAuthorDto
{
    public int BookAuthorId { get; set; }
    public int AuthorId { get; set; }
    public string Name { get; set; } = String.Empty;
}