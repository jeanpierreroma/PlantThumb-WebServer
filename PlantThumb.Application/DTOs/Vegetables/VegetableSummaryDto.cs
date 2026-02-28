namespace PlantThumb.Application.DTOs.Vegetables;

public class VegetableSummaryDto
{
    public Guid Id { get; init; }
    public int? SourceVegetableId { get; init; }
    public string VegetableCode { get; init; } = string.Empty;
    public int CatalogId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string ThumbnailImage { get; init; } = string.Empty;
    public string Season { get; init; } = string.Empty;
    public int DaysToGermination { get; init; }
    public int DaysToHarvestSeeds { get; init; }
    public int DaysToHarvestSeedlings { get; init; }
    public int PestCount { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }
}
