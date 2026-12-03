using System.ComponentModel.DataAnnotations;

namespace CSCI_3110_Library_Management_System.Models.DTO;

/// <summary>
/// Fields a client sends to check out a book to a user.
/// </summary>
public class LoanRequest
{
    [Range(1, int.MaxValue)]
    public int BookId { get; set; }
    [Required]
    public string UserId { get; set; } = String.Empty;
    [DataType(DataType.Date)]
    public DateTime DueDate { get; set; }
}