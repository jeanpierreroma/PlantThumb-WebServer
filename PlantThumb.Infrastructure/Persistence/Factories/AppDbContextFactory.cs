using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System.Text.Json;

namespace PlantThumb.Infrastructure.Persistence.Factories;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var apiProjectPath = ResolveApiProjectPath();

        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? TryReadConnectionString(Path.Combine(apiProjectPath, "appsettings.Development.json"))
            ?? TryReadConnectionString(Path.Combine(apiProjectPath, "appsettings.json"))
            ?? "Host=localhost;Port=5432;Database=plantthumb;Username=plantthumb;Password=plantthumb";

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseNpgsql(connectionString);

        return new AppDbContext(optionsBuilder.Options);
    }

    private static string ResolveApiProjectPath()
    {
        var currentDirectory = Directory.GetCurrentDirectory();
        var localCandidate = Path.Combine(currentDirectory, "PlantThumb.Api");
        if (Directory.Exists(localCandidate))
        {
            return localCandidate;
        }

        var siblingCandidate = Path.GetFullPath(Path.Combine(currentDirectory, "..", "PlantThumb.Api"));
        if (Directory.Exists(siblingCandidate))
        {
            return siblingCandidate;
        }

        return currentDirectory;
    }

    private static string? TryReadConnectionString(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return null;
        }

        using var stream = File.OpenRead(filePath);
        using var document = JsonDocument.Parse(stream);

        if (!document.RootElement.TryGetProperty("ConnectionStrings", out var connectionStrings))
        {
            return null;
        }

        if (!connectionStrings.TryGetProperty("DefaultConnection", out var defaultConnection))
        {
            return null;
        }

        return defaultConnection.GetString();
    }
}
