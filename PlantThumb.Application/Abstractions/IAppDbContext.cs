using Microsoft.EntityFrameworkCore;
using PlantThumb.Domain.Entities;

namespace PlantThumb.Application.Abstractions;

public interface IAppDbContext
{
    DbSet<Vegetable> Vegetables { get; }
    DbSet<Pest> Pests { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
