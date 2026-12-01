namespace CSCI_3110_Library_Management_System.Models.Entities;

/// <summary>
/// Physical condition of a book, from best (Pristine) to worst (Bad).
/// </summary>
public enum BookCondition
{
    Pristine,
    Good,
    Average,
    Poor,
    Bad
}