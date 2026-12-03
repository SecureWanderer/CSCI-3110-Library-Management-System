using System.ComponentModel.DataAnnotations;

namespace CSCI_3110_Library_Management_System.Models.Entities;

/// <summary>
/// A book author. Linked to books through BookAuthor.
/// </summary>
public class Author
{
    public int Id { get; set; }
    [Required, StringLength(128)]
    public string FirstName { get; set; } = String.Empty;
    [Required, StringLength(128)]
    public string LastName { get; set; } = String.Empty;
    public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
}