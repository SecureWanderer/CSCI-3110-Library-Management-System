namespace CSCI_3110_Library_Management_System.Models.Entities;

/// <summary>
/// Join entity for the many-to-many link between books and authors.
/// </summary>
public class BookAuthor
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public Book? Book { get; set; }
    public int AuthorId { get; set; }
    public Author? Author { get; set; }
}