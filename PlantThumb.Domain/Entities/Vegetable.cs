namespace PlantThumb.Domain.Entities;

public class Vegetable
{
    public Guid Id { get; set; }
    public int? SourceVegetableId { get; set; }
    public string VegetableCode { get; set; } = string.Empty;
    public int CatalogId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ThumbnailImage { get; set; } = string.Empty;
    public string SeedDepth { get; set; } = string.Empty;
    public string GerminationSoilTemp { get; set; } = string.Empty;
    public int DaysToGermination { get; set; }
    public string SowIndoors { get; set; } = string.Empty;
    public string SowOutdoors { get; set; } = string.Empty;
    public string PhRange { get; set; } = string.Empty;
    public string GrowingSoilTemp { get; set; } = string.Empty;
    public string SpacingBeds { get; set; } = string.Empty;
    public string Watering { get; set; } = string.Empty;
    public string Light { get; set; } = string.Empty;
    public string GoodCompanions { get; set; } = string.Empty;
    public string BadCompanions { get; set; } = string.Empty;
    public string? SowingDescription { get; set; }
    public string GrowingDescription { get; set; } = string.Empty;
    public string HarvestDescription { get; set; } = string.Empty;
    public bool? Active { get; set; }
    public string Season { get; set; } = string.Empty;
    public int DaysToHarvestSeeds { get; set; }
    public int DaysToHarvestSeedlings { get; set; }
    public string HealthBenefits { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public List<Pest> Pests { get; set; } = [];
}
