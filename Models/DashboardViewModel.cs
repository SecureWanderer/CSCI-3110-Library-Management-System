namespace CSCI_3110_Library_Management_System.Models;

/// <summary>
/// Summary counts shown on the employee dashboard.
/// </summary>
public class DashboardViewModel
{
    public int UserCount { get; set; }
    public int EmployeeCount { get; set; }
    public int CheckedOutCount { get; set; }
    public int OverdueCount { get; set; }
}