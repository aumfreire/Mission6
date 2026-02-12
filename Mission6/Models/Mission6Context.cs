using Microsoft.EntityFrameworkCore;

namespace Mission6.Models;

public class Mission6Context : DbContext
{
    public Mission6Context(DbContextOptions<Mission6Context> options) : base(options) {} // constructor

    public DbSet<Movie> Movie { get; set; }
}