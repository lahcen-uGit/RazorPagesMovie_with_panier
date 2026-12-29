using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesMovie.Models;
using RazorPagesMovie.Services;

namespace RazorPagesMovie.Pages.Catalogue;

// Page "Catalogue" : affiche tous les films, avec un bouton "Ajouter au panier"
public class IndexModel : PageModel
{
    private readonly RazorPagesMovieContext _context;
    private readonly CartService _cart;

    public IndexModel(RazorPagesMovieContext context, CartService cart)
    {
        _context = context;
        _cart = cart;
    }

    public IList<Movie> Movies { get; set; } = new List<Movie>();

    public async Task OnGetAsync()
    {
        // Tous les films, triés par titre
        Movies = await _context.Movie
            .OrderBy(m => m.Title)
            .ToListAsync();
    }

    // Appelé par le bouton "Ajouter au panier" (formulaire avec asp-page-handler="AddToCart")
    public async Task<IActionResult> OnPostAddToCartAsync(int id)
    {
        var movie = await _context.Movie.FindAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        _cart.Add(id);
        TempData["CartMessage"] = $"« {movie.Title} » a été ajouté au panier.";

        return RedirectToPage();   // revenir au catalogue (POST-Redirect-GET)
    }
}
