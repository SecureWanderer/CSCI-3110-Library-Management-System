using System.ComponentModel.DataAnnotations.Schema;

namespace CSCI_3110_Library_Management_System.Models.Entities;

public class Loan
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public Book? Book { get; set; }
    public string UserId { get; set; } = String.Empty;
    public AppUser? User { get; set; }
    public DateTime CheckedOutAt { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnedAt { get; set; }

    [NotMapped]
    public bool isOverdue => ReturnedAt == null && DueDate < DateTime.UtcNow;

}