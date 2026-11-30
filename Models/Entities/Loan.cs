using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CSCI_3110_Library_Management_System.Models.Entities;

public class Loan
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public Book? Book { get; set; }
    public string UserId { get; set; } = String.Empty;
    public AppUser? User { get; set; }
    [DataType(DataType.Date)]
    public DateTime CheckedOutAt { get; set; }
    [DataType(DataType.Date)]
    public DateTime DueDate { get; set; }
    [DataType(DataType.Date)]
    public DateTime? ReturnedAt { get; set; }

    [NotMapped]
    public bool IsOverdue => ReturnedAt == null && DueDate < DateTime.UtcNow;

}