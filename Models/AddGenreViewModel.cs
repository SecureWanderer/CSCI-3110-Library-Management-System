using System.ComponentModel.DataAnnotations;
using CSCI_3110_Library_Management_System.Models.Entities;

namespace CSCI_3110_Library_Management_System.Models;

/// <summary>
/// Form model for adding a genre, with the existing genres for display.
/// </summary>
public class AddGenreViewModel
{
    [Required, StringLength(128)]
    public string Name { get; set; } = string.Empty;
    public IEnumerable<Genre> ExistingGenres { get; set; } = new List<Genre>();
}