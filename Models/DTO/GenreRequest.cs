using System.ComponentModel.DataAnnotations;

namespace CSCI_3110_Library_Management_System.Models.DTO;

/// <summary>
/// Fields a client may send to create or update a genre.
/// </summary>
public class GenreRequest
{
    [Required, StringLength(128)]
    public string Name { get; set; } = String.Empty;
}