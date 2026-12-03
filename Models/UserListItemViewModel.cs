namespace CSCI_3110_Library_Management_System.Models;

/// <summary>
/// One row in the user and employee lists.
/// </summary>
public class UserListItemViewModel
{
    public string Id { get; set; } = string.Empty;
    public string FirstName { get; set; } = String.Empty;
    public string LastName { get; set; } = String.Empty;
    public string Email { get; set; } = String.Empty;
}