using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PlantThumb.Domain.Entities;
using PlantThumb.Infrastructure.Persistence;
using PlantThumb.Infrastructure.Seeding.Models;
using PlantThumb.Infrastructure.Utilities;

namespace PlantThumb.Infrastructure.Seeding;

public class ExampleDataSeeder(IOptions<SeedOptions> options, ILogger<ExampleDataSeeder> logger)
{
    public async Task SeedAsync(AppDbContext dbContext, string contentRootPath, CancellationToken cancellationToken = default)
    {
        var dataFilePath = ResolveDataFilePath(contentRootPath);
        if (!File.Exists(dataFilePath))
        {
            logger.LogWarning("Seed file was not found at {SeedFilePath}. Skipping data import.", dataFilePath);
            return;
        }

        var json = await File.ReadAllTextAsync(dataFilePath, cancellationToken);
        var records = JsonSerializer.Deserialize<List<ExampleVegetableRecord>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (records is null || records.Count == 0)
        {
            logger.LogWarning("Seed file {SeedFilePath} did not contain any vegetable records.", dataFilePath);
            return;
        }

        var vegetables = await dbContext.Vegetables
            .Include(x => x.Pests)
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        var now = DateTimeOffset.UtcNow;

        foreach (var record in records)
        {
            var vegetableId = DeterministicGuidGenerator.Create($"vegetable:{record.VegetableId}:{record.VegetableCode}:{record.Name}");

            if (!vegetables.TryGetValue(vegetableId, out var vegetable))
            {
                vegetable = new Vegetable
                {
                    Id = vegetableId,
                    CreatedAt = now,
                    UpdatedAt = now
                };

                dbContext.Vegetables.Add(vegetable);
                vegetables[vegetableId] = vegetable;
            }

            MapVegetable(record, vegetable, now);
            SyncPests(vegetable, record.Pests, now);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private string ResolveDataFilePath(string contentRootPath)
    {
        var configuredPath = options.Value.DataFilePath;
        if (Path.IsPathRooted(configuredPath))
        {
            return configuredPath;
        }

        var contentRootCandidate = Path.Combine(contentRootPath, configuredPath);
        if (File.Exists(contentRootCandidate))
        {
            return contentRootCandidate;
        }

        var domainProjectCandidate = Path.GetFullPath(Path.Combine(contentRootPath, "..", "PlantThumb.Domain", configuredPath));
        if (File.Exists(domainProjectCandidate))
        {
            return domainProjectCandidate;
        }

        return Path.Combine(AppContext.BaseDirectory, Path.GetFileName(configuredPath));
    }

    private static void MapVegetable(ExampleVegetableRecord record, Vegetable vegetable, DateTimeOffset now)
    {
        vegetable.SourceVegetableId = record.VegetableId;
        vegetable.VegetableCode = record.VegetableCode.Trim();
        vegetable.CatalogId = record.CatalogId;
        vegetable.Name = record.Name.Trim();
        vegetable.Description = record.Description.Trim();
        vegetable.ThumbnailImage = record.ThumbnailImage.Trim();
        vegetable.SeedDepth = record.SeedDepth.Trim();
        vegetable.GerminationSoilTemp = record.GerminationSoilTemp.Trim();
        vegetable.DaysToGermination = record.DaysToGermination;
        vegetable.SowIndoors = record.SowIndoors.Trim();
        vegetable.SowOutdoors = record.SowOutdoors.Trim();
        vegetable.PhRange = record.PhRange.Trim();
        vegetable.GrowingSoilTemp = record.GrowingSoilTemp.Trim();
        vegetable.SpacingBeds = record.SpacingBeds.Trim();
        vegetable.Watering = record.Watering.Trim();
        vegetable.Light = record.Light.Trim();
        vegetable.GoodCompanions = record.GoodCompanions.Trim();
        vegetable.BadCompanions = record.BadCompanions.Trim();
        vegetable.SowingDescription = string.IsNullOrWhiteSpace(record.SowingDescription) ? null : record.SowingDescription.Trim();
        vegetable.GrowingDescription = record.GrowingDescription.Trim();
        vegetable.HarvestDescription = record.HarvestDescription.Trim();
        vegetable.Active = record.Active;
        vegetable.Season = record.Season.Trim();
        vegetable.DaysToHarvestSeeds = record.DaysToHarvestSeeds;
        vegetable.DaysToHarvestSeedlings = record.DaysToHarvestSeedlings;
        vegetable.HealthBenefits = record.HealthBenefits.Trim();
        vegetable.UpdatedAt = now;
    }

    private static void SyncPests(Vegetable vegetable, IReadOnlyCollection<ExamplePestRecord> pestRecords, DateTimeOffset now)
    {
        var existingPests = vegetable.Pests.ToDictionary(x => x.Id);

        foreach (var pestRecord in pestRecords)
        {
            var pestId = DeterministicGuidGenerator.Create($"vegetable:{vegetable.Id}:pest:{pestRecord.Name}:{pestRecord.Photo}:{pestRecord.Description}");

            if (!existingPests.TryGetValue(pestId, out var pest))
            {
                pest = new Pest
                {
                    Id = pestId,
                    VegetableId = vegetable.Id,
                    CreatedAt = now,
                    UpdatedAt = now
                };

                vegetable.Pests.Add(pest);
                existingPests[pestId] = pest;
            }

            pest.Name = pestRecord.Name.Trim();
            pest.Description = pestRecord.Description.Trim();
            pest.Symptoms = pestRecord.Symptoms.Trim();
            pest.Treatment = pestRecord.Treatment.Trim();
            pest.Photo = pestRecord.Photo.Trim();
            pest.UpdatedAt = now;
        }
    }
}
