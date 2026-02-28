namespace PlantThumb.Infrastructure.Seeding;

public class SeedOptions
{
    public const string SectionName = "Seeding";

    public bool Enabled { get; set; }
    public string DataFilePath { get; set; } = "ExampleData.json";
}
