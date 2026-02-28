using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlantThumb.Domain.Entities;

namespace PlantThumb.Infrastructure.Persistence.Configurations;

public class PestConfiguration : IEntityTypeConfiguration<Pest>
{
    public void Configure(EntityTypeBuilder<Pest> builder)
    {
        builder.ToTable("Pests");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Photo).HasMaxLength(2048).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.UpdatedAt).IsRequired();

        builder.HasIndex(x => x.Name);
        builder.HasIndex(x => x.VegetableId);
    }
}
