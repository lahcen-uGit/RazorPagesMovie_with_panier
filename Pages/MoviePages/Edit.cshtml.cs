using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesMovie.Models;
using RazorPagesMovie.Services;

namespace RazorPagesMovie.Pages.MoviePages;

public class EditModel : PageModel
{
    private readonly RazorPagesMovieContext _context;
    private readonly MovieImageService _images;

    public EditModel(RazorPagesMovieContext context, MovieImageService images)
    {
        _context = context;
        _images = images;
    }

    [BindProperty]
    public Movie Movie { get; set; } = default!;

    // Nouvelle image (facultative : si vide, on garde l'image actuelle)
    [BindProperty]
    [Display(Name = "Nouvelle image (facultatif)")]
    public IFormFile? ImageFile { get; set; }

    // Adresse de l'image actuelle, pour l'afficher dans le formulaire
    public string? CurrentImageUrl { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var movie = await _context.Movie.FirstOrDefaultAsync(m => m.Id == id);
        if (movie is null)
        {
            return NotFound();
        }
        Movie = movie;
        CurrentImageUrl = _images.GetUrl(movie.Id);
        return Page();
    }

    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        // Vérifier le format et la taille de la nouvelle image (si elle existe)
        var imageError = _images.Validate(ImageFile);
        if (imageError != null)
        {
            ModelState.AddModelError(nameof(ImageFile), imageError);
        }

        if (!ModelState.IsValid)
        {
            CurrentImageUrl = _images.GetUrl(Movie.Id);
            return Page();
        }

        _context.Attach(Movie).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!MovieExists(Movie.Id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        // Remplacer l'image seulement si une nouvelle a été choisie
        if (ImageFile != null && ImageFile.Length > 0)
        {
            await _images.SaveAsync(Movie.Id, ImageFile);
        }

        return RedirectToPage("./Index");
    }

    private bool MovieExists(int id)
    {
        return _context.Movie.Any(e => e.Id == id);
    }
}
