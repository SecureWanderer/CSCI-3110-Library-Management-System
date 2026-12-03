namespace CSCI_3110_Library_Management_System.Models.DTO;

/// <summary>
/// JSON shape of a loan returned by the API.
/// </summary>
public class LoanDto
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string BookTitle { get; set; } = String.Empty;
    public string UserId { get; set; } = String.Empty;
    public string UserName { get; set; } = String.Empty;
    public DateTime CheckedOutAt { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnedAt { get; set; }
    public bool IsOverdue { get; set; }
}