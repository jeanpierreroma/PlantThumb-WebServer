using Microsoft.EntityFrameworkCore;
using PlantThumb.Application.Abstractions;
using PlantThumb.Domain.Entities;
using PlantThumb.Infrastructure.Persistence.Configurations;

namespace PlantThumb.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<Vegetable> Vegetables => Set<Vegetable>();
    public DbSet<Pest> Pests => Set<Pest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new VegetableConfiguration());
        modelBuilder.ApplyConfiguration(new PestConfiguration());
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;

        foreach (var entry in ChangeTracker.Entries())
        {
            switch (entry.Entity)
            {
                case Vegetable vegetable:
                    if (entry.State == EntityState.Added && vegetable.CreatedAt == default)
                    {
                        vegetable.CreatedAt = now;
                    }

                    if (entry.State is EntityState.Added or EntityState.Modified)
                    {
                        vegetable.UpdatedAt = now;
                    }

                    break;

                case Pest pest:
                    if (entry.State == EntityState.Added && pest.CreatedAt == default)
                    {
                        pest.CreatedAt = now;
                    }

                    if (entry.State is EntityState.Added or EntityState.Modified)
                    {
                        pest.UpdatedAt = now;
                    }

                    break;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
