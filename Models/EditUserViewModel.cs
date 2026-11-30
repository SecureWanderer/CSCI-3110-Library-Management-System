using System.ComponentModel.DataAnnotations;

namespace CSCI_3110_Library_Management_System.Models;

/// <summary>
/// Form model for a user editing their own first and last name.
/// </summary>
public class EditUserViewModel
{
    [Required, StringLength(128)]
    [Display(Name = "First name")]
    public string FirstName { get; set; } = String.Empty;
    [Required, StringLength(128)]
    [Display(Name = "Last name")]
    public string LastName { get; set; } = String.Empty;
}