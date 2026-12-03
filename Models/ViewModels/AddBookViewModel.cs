using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using CSCI_3110_Library_Management_System.Models.Entities;

namespace CSCI_3110_Library_Management_System.Models.ViewModels;

public class AddBookViewModel
{
    public int BookId { get; set; }
    
    [StringLength(13, MinimumLength = 10)]
    public string Isbn { get; set; } = string.Empty;

    [Required, StringLength(512)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public DateTime ReleaseDate { get; set; }

    [Required, StringLength(128)]
    public string Section { get; set; } = string.Empty;

    [Required, StringLength(128)]
    public string Shelf { get; set; } = string.Empty;

    [Required]
    public BookCondition Condition { get; set; }

    public string AuthorNames { get; set; } = string.Empty;

    public List<int> GenreIds { get; set; } = new();

    public IEnumerable<SelectListItem> Genres { get; set; }
        = new List<SelectListItem>();
}