using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlantThumb.Domain.Entities;

namespace PlantThumb.Infrastructure.Persistence.Configurations;

public class VegetableConfiguration : IEntityTypeConfiguration<Vegetable>
{
    public void Configure(EntityTypeBuilder<Vegetable> builder)
    {
        builder.ToTable("Vegetables");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.VegetableCode).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.ThumbnailImage).HasMaxLength(2048).IsRequired();
        builder.Property(x => x.SeedDepth).HasMaxLength(100).IsRequired();
        builder.Property(x => x.GerminationSoilTemp).HasMaxLength(100).IsRequired();
        builder.Property(x => x.SowIndoors).HasMaxLength(200).IsRequired();
        builder.Property(x => x.SowOutdoors).HasMaxLength(200).IsRequired();
        builder.Property(x => x.PhRange).HasMaxLength(100).IsRequired();
        builder.Property(x => x.GrowingSoilTemp).HasMaxLength(100).IsRequired();
        builder.Property(x => x.SpacingBeds).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Watering).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Light).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Season).HasMaxLength(200).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.UpdatedAt).IsRequired();

        builder.HasIndex(x => x.Name);
        builder.HasIndex(x => x.VegetableCode);
        builder.HasIndex(x => x.SourceVegetableId);

        builder.HasMany(x => x.Pests)
            .WithOne(x => x.Vegetable)
            .HasForeignKey(x => x.VegetableId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
