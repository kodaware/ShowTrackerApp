using Microsoft.EntityFrameworkCore;
using ShowTracker.Domain.Entities;


namespace ShowTracker.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public DbSet<Show> Shows => Set<Show>();

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
}
