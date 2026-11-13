namespace CSCI_3110_Library_Management_System.Models.Entities;

public class BookGenre
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public Book? Book { get; set; }
    public int GenreId { get; set; }
    public Genre? Genre { get; set; }
}