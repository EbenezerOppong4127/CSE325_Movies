using Microsoft.EntityFrameworkCore;
using MvcMovie.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var context = new MvcMovieContext(
            serviceProvider.GetRequiredService<DbContextOptions<MvcMovieContext>>());

        // Make sure the database is created
        context.Database.EnsureCreated();

        // If movies already exist, don't add more
        if (context.Movie.Any()) return;

        // ── ADD YOUR OWN FAVORITE MOVIES HERE ──
        context.Movie.AddRange(
            new Movie
            {
                Title = "The Dark Knight",
                ReleaseDate = DateTime.Parse("2008-07-18"),
                Genre = "Action",
                Price = 9.99M,
                Rating = "PG-13"
            },
            new Movie
            {
                Title = "Inception",
                ReleaseDate = DateTime.Parse("2010-07-16"),
                Genre = "Sci-Fi",
                Price = 9.99M,
                Rating = "PG-13"
            },
            new Movie
            {
                Title = "Interstellar",
                ReleaseDate = DateTime.Parse("2014-11-07"),
                Genre = "Sci-Fi",
                Price = 9.99M,
                Rating = "PG-13"
            },
            new Movie
            {
                Title = "The Matrix",
                ReleaseDate = DateTime.Parse("1999-03-31"),
                Genre = "Action",
                Price = 7.99M,
                Rating = "R"
            }
        );

        context.SaveChanges();
    }
}