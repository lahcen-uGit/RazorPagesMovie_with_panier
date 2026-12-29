using System.Text.Json;

namespace RazorPagesMovie.Services;

// Le panier est gardé dans un COOKIE du navigateur (pas besoin de connexion).
// Le cookie contient seulement : Id du film -> quantité, écrit en JSON.
// Exemple : {"3":2,"7":1} = 2 fois le film 3, 1 fois le film 7.
public class CartService
{
    private const string CookieName = "Cart";
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CartService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }





    // Lire le panier depuis le cookie envoyé par le navigateur
    // sert à lire le panier depuis le cookie et à le rendre sous forme de dictionnaire
    public Dictionary<int, int> GetItems()
    {
        var json = _httpContextAccessor.HttpContext!.Request.Cookies[CookieName]; // outil injecter 

        if (json == null)
        {
            return new Dictionary<int, int>();   // pas de cookie = panier vide
        }

        try
        {    //transformer le texte en dictionnaire

            return JsonSerializer.Deserialize<Dictionary<int, int>>(json) ?? new Dictionary<int, int>();
        }
        catch (JsonException)
        {
            // Le cookie a été abîmé ou modifié à la main : on repart d'un panier vide
            return new Dictionary<int, int>();
        }
    }



    // Écrire le panier dans le cookie (le navigateur le garde 30 jours)
    private void Save(Dictionary<int, int> items)
    {
        var json = JsonSerializer.Serialize(items);  // Transformer le dictionnaire en texte JSON

        var options = new CookieOptions
        {
            Expires = DateTimeOffset.Now.AddDays(30),   // durée de vie du cookie
            HttpOnly = true,                            // JavaScript ne peut pas le lire
            IsEssential = true
        };

        _httpContextAccessor.HttpContext!.Response.Cookies.Append(CookieName, json, options);
    }







    // Ajouter un film (ou augmenter sa quantité s'il y est déjà)
    public void Add(int movieId)
    {
        var items = GetItems(); // LIRE le panier depuis le cookie 

        if (items.ContainsKey(movieId))   // s il existe deja on incremente la quantite
        {
            items[movieId] = items[movieId] + 1;
        }
        else
        {
            items[movieId] = 1;
        }

        Save(items);  // sert à l'enregistrer dans le cookie
    }






    // Changer la quantité (0 ou moins = retirer le film)
    public void SetQuantity(int movieId, int quantity)
    {
        var items = GetItems();

        if (quantity <= 0)
        {
            items.Remove(movieId);
        }
        else
        {
            items[movieId] = quantity;
        }

        Save(items);
    }

    // Retirer un film du panier
    public void Remove(int movieId)
    {
        var items = GetItems();
        items.Remove(movieId);
        Save(items);
    }

    // Vider le panier = supprimer le cookie
    public void Clear()
    {
        _httpContextAccessor.HttpContext!.Response.Cookies.Delete(CookieName);
    }

    // Nombre total d'articles (pour le compteur "Panier (n)" du menu)
    public int Count()
    {
        return GetItems().Values.Sum();
    }
}
