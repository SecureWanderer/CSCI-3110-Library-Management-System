using System.ComponentModel.DataAnnotations;
using CSCI_3110_Library_Management_System.Models.Entities;

namespace CSCI_3110_Library_Management_System.Models.DTO;

/// <summary>
/// Fields a client may send to create or update a book.
/// </summary>
public class BookRequest
{
    [Required, StringLength(13, MinimumLength = 10)]
    public string Isbn { get; set; } = String.Empty;
    [Required, StringLength(512)]
    public string Title { get; set; } = String.Empty;
    [DataType(DataType.Date)]
    public DateTime ReleaseDate { get; set; }
    [Required, StringLength(128)]
    public string Section { get; set; } = String.Empty;
    [Required, StringLength(128)]
    public string Shelf { get; set; } = String.Empty;
    [EnumDataType(typeof(BookCondition))]
    public BookCondition Condition { get; set; }
}