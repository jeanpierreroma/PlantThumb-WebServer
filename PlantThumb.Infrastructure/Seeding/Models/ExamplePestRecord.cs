using System.Text.Json.Serialization;

namespace PlantThumb.Infrastructure.Seeding.Models;

public class ExamplePestRecord
{
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; init; } = string.Empty;

    [JsonPropertyName("symptoms")]
    public string Symptoms { get; init; } = string.Empty;

    [JsonPropertyName("treatment")]
    public string Treatment { get; init; } = string.Empty;

    [JsonPropertyName("photo")]
    public string Photo { get; init; } = string.Empty;
}
