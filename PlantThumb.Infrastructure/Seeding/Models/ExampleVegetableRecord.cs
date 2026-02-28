using System.Text.Json.Serialization;

namespace PlantThumb.Infrastructure.Seeding.Models;

public class ExampleVegetableRecord
{
    [JsonPropertyName("VegetableId")]
    public int? VegetableId { get; init; }

    [JsonPropertyName("VegetableCode")]
    public string VegetableCode { get; init; } = string.Empty;

    [JsonPropertyName("CatalogId")]
    public int CatalogId { get; init; }

    [JsonPropertyName("Name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("Description")]
    public string Description { get; init; } = string.Empty;

    [JsonPropertyName("ThumbnailImage")]
    public string ThumbnailImage { get; init; } = string.Empty;

    [JsonPropertyName("SeedDepth")]
    public string SeedDepth { get; init; } = string.Empty;

    [JsonPropertyName("GerminationSoilTemp")]
    public string GerminationSoilTemp { get; init; } = string.Empty;

    [JsonPropertyName("DaysToGermination")]
    public int DaysToGermination { get; init; }

    [JsonPropertyName("SowIndoors")]
    public string SowIndoors { get; init; } = string.Empty;

    [JsonPropertyName("SowOutdoors")]
    public string SowOutdoors { get; init; } = string.Empty;

    [JsonPropertyName("PhRange")]
    public string PhRange { get; init; } = string.Empty;

    [JsonPropertyName("GrowingSoilTemp")]
    public string GrowingSoilTemp { get; init; } = string.Empty;

    [JsonPropertyName("SpacingBeds")]
    public string SpacingBeds { get; init; } = string.Empty;

    [JsonPropertyName("Watering")]
    public string Watering { get; init; } = string.Empty;

    [JsonPropertyName("Light")]
    public string Light { get; init; } = string.Empty;

    [JsonPropertyName("GoodCompanions")]
    public string GoodCompanions { get; init; } = string.Empty;

    [JsonPropertyName("BadCompanions")]
    public string BadCompanions { get; init; } = string.Empty;

    [JsonPropertyName("SowingDescription")]
    public string? SowingDescription { get; init; }

    [JsonPropertyName("GrowingDescription")]
    public string GrowingDescription { get; init; } = string.Empty;

    [JsonPropertyName("HarvestDescription")]
    public string HarvestDescription { get; init; } = string.Empty;

    [JsonPropertyName("Active")]
    public bool? Active { get; init; }

    [JsonPropertyName("Season")]
    public string Season { get; init; } = string.Empty;

    [JsonPropertyName("DaysToHarvestSeeds")]
    public int DaysToHarvestSeeds { get; init; }

    [JsonPropertyName("DaysToHarvestSeedlings")]
    public int DaysToHarvestSeedlings { get; init; }

    [JsonPropertyName("HealthBenefits")]
    public string HealthBenefits { get; init; } = string.Empty;

    [JsonPropertyName("Pests")]
    public List<ExamplePestRecord> Pests { get; init; } = [];
}
