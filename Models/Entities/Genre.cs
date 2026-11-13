namespace CSCI_3110_Library_Management_System.Models.Entities;

public class Genre
{
    public int Id { get; set; }
    public string Name { get; set; } = String.Empty;
    public ICollection<BookGenre> BookGenres { get; set; } = new List<BookGenre>();
}