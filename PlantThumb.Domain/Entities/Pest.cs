namespace PlantThumb.Domain.Entities;

public class Pest
{
    public Guid Id { get; set; }
    public Guid VegetableId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Symptoms { get; set; } = string.Empty;
    public string Treatment { get; set; } = string.Empty;
    public string Photo { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Vegetable Vegetable { get; set; } = null!;
}
