using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PlantThumb.Application.Abstractions;
using PlantThumb.Infrastructure.Persistence;
using PlantThumb.Infrastructure.Seeding;

namespace PlantThumb.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Host=localhost;Port=5432;Database=plantthumb;Username=plantthumb;Password=plantthumb";

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());
        services.AddScoped<ExampleDataSeeder>();
        services.Configure<SeedOptions>(seedOptions =>
        {
            var section = configuration.GetSection(SeedOptions.SectionName);
            seedOptions.Enabled = bool.TryParse(section[nameof(SeedOptions.Enabled)], out var enabled) && enabled;
            seedOptions.DataFilePath = section[nameof(SeedOptions.DataFilePath)] ?? seedOptions.DataFilePath;
        });

        return services;
    }
}
