namespace CSCI_3110_Library_Management_System.Models.DTO;

/// <summary>
/// JSON shape of a user returned by the API, with their loans on GetOne.
/// </summary>
public class UserDto
{
    public string Id { get; set; } = String.Empty;
    public string FirstName { get; set; } = String.Empty;
    public string LastName { get; set; } = String.Empty;
    public string Email { get; set; } = String.Empty;
    public int OpenLoanCount { get; set; }
    public List<LoanDto> Loans { get; set; } = [];
}
