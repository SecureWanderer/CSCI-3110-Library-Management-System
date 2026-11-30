namespace CSCI_3110_Library_Management_System.Models.Entities;

/// <summary>
/// A genre that books can be tagged with. Linked to books through BookGenre.
/// </summary>
public class Genre
{
    public int Id { get; set; }
    public string Name { get; set; } = String.Empty;
    public ICollection<BookGenre> BookGenres { get; set; } = new List<BookGenre>();
}