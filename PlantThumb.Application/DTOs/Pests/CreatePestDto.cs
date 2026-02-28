namespace PlantThumb.Application.DTOs.Pests;

public class CreatePestDto
{
    public Guid VegetableId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Symptoms { get; init; } = string.Empty;
    public string Treatment { get; init; } = string.Empty;
    public string Photo { get; init; } = string.Empty;
}
