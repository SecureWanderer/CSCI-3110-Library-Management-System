using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CSCI_3110_Library_Management_System.Models.Entities;

/// <summary>
/// A book checked out by a user. The loan is open until ReturnedAt is set.
/// </summary>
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

    // Calculated each time it is read, so it is not stored in the database.
    [NotMapped]
    public bool IsOverdue => ReturnedAt == null && DueDate < DateTime.UtcNow;

}