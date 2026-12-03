using System.ComponentModel.DataAnnotations;

namespace CSCI_3110_Library_Management_System.Models.Entities;

/// <summary>
/// A physical book in the library, including where it is shelved and its condition.
/// </summary>
public class Book
{
    public int Id { get; set; }
    [StringLength(13, MinimumLength = 10)]
    public string Isbn { get; set; } = String.Empty;
    [Required, StringLength(512)]
    public string Title { get; set; } = String.Empty;
    [Required, DataType(DataType.Date)]
    public DateTime ReleaseDate { get; set; }
    [Required, StringLength(128)]
    public string Section { get; set; } = String.Empty;
    [Required, StringLength(128)]
    public string Shelf { get; set; } = String.Empty;
    [Required]
    public BookCondition Condition { get; set; }
    public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
    public ICollection<BookGenre> BookGenres { get; set; } = new List<BookGenre>();
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}