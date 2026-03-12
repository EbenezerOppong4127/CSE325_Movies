using System.ComponentModel.DataAnnotations;

namespace MvcMovie.Models;

public class Movie
{
    // Unique ID for each movie — database sets this automatically
    public int Id { get; set; }

    // Movie title — [Required] means it cannot be empty
    [Required]
    public string? Title { get; set; }

    // Release date — [Display] changes the label shown on screen
    [Display(Name = "Release Date")]
    [DataType(DataType.Date)]
    public DateTime ReleaseDate { get; set; }

    // Movie genre like "Action", "Comedy" etc.
    [Required]
    public string? Genre { get; set; }

    // Price — formatted as currency on screen
    [Range(1, 1000)]
    [DataType(DataType.Currency)]
    public decimal Price { get; set; }

    // Movie rating like "PG", "PG-13", "R"
    public string? Rating { get; set; }
}