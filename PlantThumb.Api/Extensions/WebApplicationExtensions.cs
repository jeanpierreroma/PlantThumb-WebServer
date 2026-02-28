using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PlantThumb.Infrastructure.Persistence;
using PlantThumb.Infrastructure.Seeding;

namespace PlantThumb.Api.Extensions;

public static class WebApplicationExtensions
{
    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var serviceProvider = scope.ServiceProvider;

        var dbContext = serviceProvider.GetRequiredService<AppDbContext>();
        await dbContext.Database.MigrateAsync();

        var seedOptions = serviceProvider.GetRequiredService<IOptions<SeedOptions>>();
        if (app.Environment.IsDevelopment() || seedOptions.Value.Enabled)
        {
            var seeder = serviceProvider.GetRequiredService<ExampleDataSeeder>();
            await seeder.SeedAsync(dbContext, app.Environment.ContentRootPath);
        }
    }
}
