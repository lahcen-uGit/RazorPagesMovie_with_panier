using System.ComponentModel.DataAnnotations;

namespace RazorPagesMovie.Models;

public class Movie
{
    public int Id { get; set; }

    [Required]
    [RegularExpression(@"^[^0-9]*$", ErrorMessage = "Le titre ne doit pas contenir de chiffres.")]
    public string? Title { get; set; }

    [DataType(DataType.Date)]
    public DateTime ReleaseDate { get; set; }

    [Required]
    public string? Genre { get; set; }

    public decimal Price { get; set; }
    public string Rating { get; set; } = string.Empty;
}