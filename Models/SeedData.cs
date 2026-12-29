using Microsoft.EntityFrameworkCore;
using RazorPagesMovie.Services;

namespace RazorPagesMovie.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var context = new RazorPagesMovieContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<RazorPagesMovieContext>>());

        if (context == null || context.Movie == null)
        {
            throw new ArgumentNullException("Null RazorPagesMovieContext");
        }

        // Le service des images et le dossier SeedImages (à la racine du projet)
        var images = serviceProvider.GetRequiredService<MovieImageService>();
        var env = serviceProvider.GetRequiredService<IWebHostEnvironment>();
        var seedImagesFolder = Path.Combine(env.ContentRootPath, "SeedImages");

        foreach (var (film, imageFile) in GetFilms())
        {
            // 1. Ajouter le film seulement s'il n'existe pas déjà (recherche par titre)
            var movie = context.Movie.FirstOrDefault(m => m.Title == film.Title);
            if (movie == null)
            {
                context.Movie.Add(film);
                context.SaveChanges();   // la base donne l'Id au film
                movie = film;
            }

            // 2. Lui donner son image de départ, s'il n'a pas encore d'image
            var sourcePath = Path.Combine(seedImagesFolder, imageFile);
            if (images.GetUrl(movie.Id) == null && File.Exists(sourcePath))
            {
                images.CopyFromFile(movie.Id, sourcePath);   // ex : SeedImages/titanic.png -> images/movies/12.png
            }
        }
    }

    // La liste des films de départ, avec le nom de leur image dans SeedImages
    private static List<(Movie Film, string ImageFile)> GetFilms() => new()
    {
        (new Movie { Title = "When Harry Met Sally", ReleaseDate = DateTime.Parse("1989-2-12"), Genre = "Romantic Comedy", Price = 7.99M, Rating = "R" }, "when-harry-met-sally.png"),
        (new Movie { Title = "Ghostbusters ", ReleaseDate = DateTime.Parse("1984-3-13"), Genre = "Comedy", Price = 8.99M, Rating = "G" }, "ghostbusters.png"),
        (new Movie { Title = "Ghostbusters II", ReleaseDate = DateTime.Parse("1986-2-23"), Genre = "Comedy", Price = 9.99M, Rating = "G" }, "ghostbusters-ii.png"),
        (new Movie { Title = "Rio Bravo", ReleaseDate = DateTime.Parse("1959-4-15"), Genre = "Western", Price = 3.99M, Rating = "NA" }, "rio-bravo.png"),

        // Nouveaux films
        (new Movie { Title = "Inception", ReleaseDate = DateTime.Parse("2010-7-16"), Genre = "Sci-Fi", Price = 9.99M, Rating = "PG-13" }, "inception.png"),
        (new Movie { Title = "The Matrix", ReleaseDate = DateTime.Parse("1999-3-31"), Genre = "Sci-Fi", Price = 8.99M, Rating = "R" }, "the-matrix.png"),
        (new Movie { Title = "Titanic", ReleaseDate = DateTime.Parse("1997-12-19"), Genre = "Drama", Price = 7.99M, Rating = "PG-13" }, "titanic.png"),
        (new Movie { Title = "The Lion King", ReleaseDate = DateTime.Parse("1994-6-24"), Genre = "Animation", Price = 6.99M, Rating = "G" }, "the-lion-king.png"),
        (new Movie { Title = "Jurassic Park", ReleaseDate = DateTime.Parse("1993-6-11"), Genre = "Adventure", Price = 7.49M, Rating = "PG-13" }, "jurassic-park.png"),
        (new Movie { Title = "Interstellar", ReleaseDate = DateTime.Parse("2014-11-7"), Genre = "Sci-Fi", Price = 10.99M, Rating = "PG-13" }, "interstellar.png"),
    };
}
