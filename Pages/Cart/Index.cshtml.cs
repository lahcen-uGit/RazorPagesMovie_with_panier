using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesMovie.Models;
using RazorPagesMovie.Services;

namespace RazorPagesMovie.Pages.Cart;

// Une ligne du panier : un film + sa quantité
public class CartLine
{
    public Movie Movie { get; set; } = default!;
    public int Quantity { get; set; }
    public decimal Total => Movie.Price * Quantity;
}

public class IndexModel : PageModel
{
    private readonly RazorPagesMovieContext _context;
    private readonly CartService _cart;

    public IndexModel(RazorPagesMovieContext context, CartService cart)
    {
        _context = context;
        _cart = cart;
    }

    public List<CartLine> Lines { get; set; } = new();

    public decimal GrandTotal => Lines.Sum(l => l.Total);

    public async Task OnGetAsync()
    {
        // 1. Le panier (cookie) ne contient que des Id et des quantités
        var items = _cart.GetItems();
        var ids = items.Keys.ToList();

        // 2. On va chercher les films correspondants dans la base
        var movies = await _context.Movie
            .Where(m => ids.Contains(m.Id))
            .ToListAsync();

        // 3. On assemble les lignes du panier
        Lines = movies
            .Select(m => new CartLine { Movie = m, Quantity = items[m.Id] })
            .OrderBy(l => l.Movie.Title)
            .ToList();
    }






    // Changer la quantité d'un film
    public IActionResult OnPostUpdate(int id, int quantity)
    {
        _cart.SetQuantity(id, quantity);
        return RedirectToPage();
    }

    // Retirer un film du panier
    public IActionResult OnPostRemove(int id)
    {
        _cart.Remove(id);
        return RedirectToPage();
    }

    // Vider tout le panier
    public IActionResult OnPostClear()
    {
        _cart.Clear();
        return RedirectToPage();
    }
}
