public class UpdateBookViewModel
{
    [Required]
    public int Id { get; set; }

    [Required]
    [StringLength(13)]
    public string Isbn { get; set; } = string.Empty;

    [Required]
    public string Title { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime ReleaseDate { get; set; }

    public string Section { get; set; } = string.Empty;

    public string Shelf { get; set; } = string.Empty;

    public BookCondition Condition { get; set; }

    [MinLength(1, ErrorMessage = "Select at least one genre.")]
    public List<int> GenreIds { get; set; } = new();

    public List<int> AuthorIds { get; set; } = new();

    public List<Genre> AvailableGenres { get; set; } = new();

    public List<Author> AvailableAuthors { get; set; } = new();
}