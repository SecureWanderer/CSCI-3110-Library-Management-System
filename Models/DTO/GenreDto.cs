namespace CSCI_3110_Library_Management_System.Models.DTO;

/// <summary>
/// JSON shape of a genre returned by the API, with its books on GetOne.
/// </summary>
public class GenreDto
{
    public int Id { get; set; }
    public string Name { get; set; } = String.Empty;
    public int BookCount { get; set; }
    public List<GenreBookDto> Books { get; set; } = [];
}