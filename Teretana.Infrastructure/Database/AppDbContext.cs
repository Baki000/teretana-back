using Microsoft.EntityFrameworkCore;
using Teretana.Domain.Models;

namespace Teretana.Infrastructure.Database;

public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {

    }

    public DbSet<User> Users { get; set; }
    public DbSet<Workout> Workouts { get; set; }

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly);


        base.OnModelCreating(modelBuilder);

    }
}