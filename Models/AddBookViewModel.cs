public class CreateBookViewModel
{
    [StringLength(13)]
    public string Isbn { get; set; } = string.Empty;

    [Required]
    public string Title { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime ReleaseDate { get; set; }

    public string Section { get; set; } = string.Empty;

    public string Shelf { get; set; } = string.Empty;

    public BookCondition Condition { get; set; }

    [Required]
    [MinLength(1, ErrorMessage = "Select at least one genre.")]
    public List<int> GenreIds { get; set; } = new();

    [Range(1, 1000)]
    public int Quantity { get; set; } = 1;
}