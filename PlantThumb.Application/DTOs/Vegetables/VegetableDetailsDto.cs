namespace PlantThumb.Application.DTOs.Vegetables;

public class VegetableDetailsDto
{
    public Guid Id { get; init; }
    public int? SourceVegetableId { get; init; }
    public string VegetableCode { get; init; } = string.Empty;
    public int CatalogId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string ThumbnailImage { get; init; } = string.Empty;
    public string SeedDepth { get; init; } = string.Empty;
    public string GerminationSoilTemp { get; init; } = string.Empty;
    public int DaysToGermination { get; init; }
    public string SowIndoors { get; init; } = string.Empty;
    public string SowOutdoors { get; init; } = string.Empty;
    public string PhRange { get; init; } = string.Empty;
    public string GrowingSoilTemp { get; init; } = string.Empty;
    public string SpacingBeds { get; init; } = string.Empty;
    public string Watering { get; init; } = string.Empty;
    public string Light { get; init; } = string.Empty;
    public string GoodCompanions { get; init; } = string.Empty;
    public string BadCompanions { get; init; } = string.Empty;
    public string? SowingDescription { get; init; }
    public string GrowingDescription { get; init; } = string.Empty;
    public string HarvestDescription { get; init; } = string.Empty;
    public bool? Active { get; init; }
    public string Season { get; init; } = string.Empty;
    public int DaysToHarvestSeeds { get; init; }
    public int DaysToHarvestSeedlings { get; init; }
    public string HealthBenefits { get; init; } = string.Empty;
    public IReadOnlyCollection<VegetablePestDto> Pests { get; init; } = Array.Empty<VegetablePestDto>();
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }
}
