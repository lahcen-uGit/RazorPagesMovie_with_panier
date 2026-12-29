using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesMovie.Models;
using RazorPagesMovie.Services;

namespace RazorPagesMovie.Pages.MoviePages;

public class CreateModel : PageModel
{
    private readonly RazorPagesMovieContext _context;
    private readonly MovieImageService _images;

    public CreateModel(RazorPagesMovieContext context, MovieImageService images)
    {
        _context = context;
        _images = images;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public Movie Movie { get; set; } = default!;

    // L'image envoyée par le formulaire (obligatoire)
    [BindProperty]
    [Required(ErrorMessage = "L'image est obligatoire.")]
    [Display(Name = "Image")]
    public IFormFile? ImageFile { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        // Vérifier le format et la taille de l'image
        var imageError = _images.Validate(ImageFile);
        if (imageError != null)
        {
            ModelState.AddModelError(nameof(ImageFile), imageError);
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        // Enregistrer le film dans la base
        _context.Movie.Add(Movie);
        await _context.SaveChangesAsync();

        // Enregistrer l'image sur le disque
        await _images.SaveAsync(Movie.Id, ImageFile!);

        return RedirectToPage("./Index");
    }
}
