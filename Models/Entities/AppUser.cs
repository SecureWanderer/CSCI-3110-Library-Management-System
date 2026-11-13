using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace CSCI_3110_Library_Management_System.Models.Entities;

public class AppUser : IdentityUser
{
    [Required]
    public string FirstName {get; set;} = String.Empty;
    [Required]
    public string LastName {get; set;} = String.Empty;
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}