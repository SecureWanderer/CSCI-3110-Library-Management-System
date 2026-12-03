using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using CSCI_3110_Library_Management_System.Models.Entities;

namespace CSCI_3110_Library_Management_System.Models;

/// <summary>
/// Form model shared by the Add Book and Edit Book pages.
/// </summary>
public class AddBookViewModel
{
    // 0 when adding; the id of the book being changed when editing.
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

    // Comma-separated "First Last" names, e.g. "Terry Pratchett, Neil Gaiman".
    public string AuthorNames { get; set; } = string.Empty;

    // Ids of the genres selected in the form.
    public List<int> GenreIds { get; set; } = new();

    // Every genre, used to build the genre list. Not posted back.
    public IEnumerable<SelectListItem> Genres { get; set; }
        = new List<SelectListItem>();
}