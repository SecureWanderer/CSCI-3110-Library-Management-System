using System.ComponentModel.DataAnnotations;

namespace CSCI_3110_Library_Management_System.Models.DTO;

/// <summary>
/// Fields a client may send to create or update an author.
/// </summary>
public class AuthorRequest
{
    [Required, StringLength(128)]
    public string FirstName { get; set; } = String.Empty;
    [Required, StringLength(128)]
    public string LastName { get; set; } = String.Empty;
}