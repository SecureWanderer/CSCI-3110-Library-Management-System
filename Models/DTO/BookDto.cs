using CSCI_3110_Library_Management_System.Models.Entities;

namespace CSCI_3110_Library_Management_System.Models.DTO;

/// <summary>
/// JSON shape of a book returned by the API, with its authors and genres.
/// </summary>
public class BookDto
{
    public int Id { get; set; }
    public string Isbn { get; set; } = String.Empty;
    public string Title { get; set; } = String.Empty;
    public DateTime ReleaseDate { get; set; }
    public string Section { get; set; } = String.Empty;
    public string Shelf { get; set; } = String.Empty;
    public BookCondition Condition { get; set; }
    public bool IsCheckedOut { get; set; }
    public List<BookAuthorDto> Authors { get; set; } = [];
    public List<BookGenreDto> Genres { get; set; } = [];
}