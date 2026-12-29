namespace RazorPagesMovie.Services;

// Gère les images des films : elles sont stockées comme fichiers
// dans wwwroot/images/movies, et nommées avec l'Id du film (ex : 5.jpg).
// Rien n'est enregistré dans la base de données.
public class MovieImageService
{
    public static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
    public const long MaxFileSize = 5 * 1024 * 1024; // 5 Mo

    private readonly string _folder;

    public MovieImageService(IWebHostEnvironment env)
    {
        // Chemin réel sur le disque : ...\wwwroot\images\movies
        _folder = Path.Combine(env.WebRootPath, "images", "movies");
    }




    // Vérifie le format et la taille. Retourne un message d'erreur, ou null si tout va bien.
    public string? Validate(IFormFile? file)
    {
        if (file is null || file.Length == 0)
            return null; // la présence du fichier est vérifiée par [Required]

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            return "Format non autorisé (jpg, jpeg, png, gif, webp).";

        if (file.Length > MaxFileSize)
            return "L'image ne doit pas dépasser 5 Mo.";

        return null;
    }







    // Enregistre l'image du film sur le disque 
    public async Task SaveAsync(int movieId, IFormFile file)
    {
      

        //  Construire le chemin : dossier + Id + extension
        var extension = Path.GetExtension(file.FileName).ToLower();   // ".png"
        var filePath = Path.Combine(_folder, movieId + extension);    // ...\movies\12.png

        //  Creer le fichier, copier l'image dedans, puis fermer le fichier
        var stream = File.Create(filePath);
        await file.CopyToAsync(stream);
        stream.Dispose();
    }

    // Copie une image déjà présente sur le disque (ex : image de départ du seed) comme image du film.
    public void CopyFromFile(int movieId, string sourcePath)
    {
        Directory.CreateDirectory(_folder);
        Delete(movieId);

        var extension = Path.GetExtension(sourcePath).ToLowerInvariant();
        var filePath = Path.Combine(_folder, $"{movieId}{extension}");

        File.Copy(sourcePath, filePath);
    }





    // Retourne l'adresse web de l'image du film, ou null s'il n'en a pas.
    public string? GetUrl(int movieId)
    {
        //trouver l'image du film sur le disque
        var filePath = FindFile(movieId);
        if (filePath is null)
            return null;   // pas d'image pour ce film

        // 2. Transformer le chemin du disque en adresse web (ex : /images/movies/12.png)
        return "/images/movies/" + Path.GetFileName(filePath);
    }




    // Supprime l'image du film (quelle que soit son extension).
    public void Delete(int movieId)
    {
        foreach (var extension in AllowedExtensions)
        {
            var filePath = Path.Combine(_folder, $"{movieId}{extension}");
            if (File.Exists(filePath))
                File.Delete(filePath);
        }
    }

    private string? FindFile(int movieId)
    {
        // On essaie chaque extension, une par une
        foreach (var extension in AllowedExtensions)        
        {
            
            var path = Path.Combine(_folder, movieId + extension);   // …\movies\12.jpg


            if (File.Exists(path))
            {
                return path;        
            }
        }

        return null;              
    }
}
