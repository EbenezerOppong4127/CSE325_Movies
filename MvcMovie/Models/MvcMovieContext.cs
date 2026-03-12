using Microsoft.EntityFrameworkCore;

namespace MvcMovie.Models;

// This class connects our Movie model to the actual database
// DbContext = the bridge between C# objects and the database
public class MvcMovieContext : DbContext
{
    public MvcMovieContext(DbContextOptions<MvcMovieContext> options)
        : base(options)
    {
    }

    // DbSet = represents the Movies TABLE in the database
    // Every Movie object becomes a row in this table
    public DbSet<Movie> Movie { get; set; } = default!;
}