using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace CSCI_3110_Library_Management_System.Models.Entities;

/// <summary>
/// Identity user extended with a first and last name and the user's loans.
/// </summary>
public class AppUser : IdentityUser
{
    [Required, StringLength(128)]
    public string FirstName { get; set; } = String.Empty;
    [Required, StringLength(128)]
    public string LastName {get; set;} = String.Empty;
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}