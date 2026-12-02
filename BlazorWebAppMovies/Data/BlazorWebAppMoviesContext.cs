using Microsoft.EntityFrameworkCore;

namespace BlazorWebAppMovies.Data
{
    public class BlazorWebAppMoviesContext(DbContextOptions<BlazorWebAppMoviesContext> options) : DbContext(options)
    {
        public DbSet<Models.Movie> Movie { get; set; } = default!;
    }
}