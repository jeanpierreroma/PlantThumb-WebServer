namespace PlantThumb.Application.DTOs.Pests;

public class PestDetailsDto
{
    public Guid Id { get; init; }
    public Guid VegetableId { get; init; }
    public string VegetableName { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Symptoms { get; init; } = string.Empty;
    public string Treatment { get; init; } = string.Empty;
    public string Photo { get; init; } = string.Empty;
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }
}
