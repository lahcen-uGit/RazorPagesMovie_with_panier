using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesMovie.Pages.Gallery;

public class IndexModel : PageModel
{
    private readonly IWebHostEnvironment _env;

    // Types de fichiers autorisés et taille maximale (5 Mo)
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
    private const long MaxFileSize = 5 * 1024 * 1024;

    public IndexModel(IWebHostEnvironment env)
    {
        _env = env;
    }

    // Liste des adresses des images à afficher
    public List<string> Images { get; set; } = new();

    // Le fichier envoyé par le formulaire
    [BindProperty]
    public IFormFile? Upload { get; set; }

    // Chemin du dossier sur le disque : .../wwwroot/images/gallery
    private string GalleryFolder => Path.Combine(_env.WebRootPath, "images", "gallery");

    public void OnGet()
    {
        LoadImages();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // 1. Vérifier le fichier
        var extension = Path.GetExtension(Upload?.FileName ?? "").ToLowerInvariant();

        if (Upload == null || Upload.Length == 0)
            ModelState.AddModelError(nameof(Upload), "Choisis une image.");
        else if (!AllowedExtensions.Contains(extension))
            ModelState.AddModelError(nameof(Upload), "Format non autorisé (jpg, png, gif, webp).");
        else if (Upload.Length > MaxFileSize)
            ModelState.AddModelError(nameof(Upload), "L'image ne doit pas dépasser 5 Mo.");

        if (!ModelState.IsValid)
        {
            LoadImages();
            return Page();
        }

        // 2. Enregistrer le fichier sur le disque, avec un nom unique
        Directory.CreateDirectory(GalleryFolder);
        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(GalleryFolder, fileName);

        using (var stream = System.IO.File.Create(filePath))
        {
            await Upload!.CopyToAsync(stream);
        }

        // 3. Revenir à la galerie (POST-Redirect-GET)
        return RedirectToPage();
    }

    // Lire le dossier et construire la liste des adresses
    private void LoadImages()
    {
        if (!Directory.Exists(GalleryFolder))
            return;

        Images = Directory.GetFiles(GalleryFolder)
            .Where(f => AllowedExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
            .OrderByDescending(f => System.IO.File.GetCreationTime(f))
            .Select(f => "/images/gallery/" + Path.GetFileName(f))
            .ToList();
    }
}
