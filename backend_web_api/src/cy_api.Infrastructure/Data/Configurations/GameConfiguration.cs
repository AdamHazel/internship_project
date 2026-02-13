using cy_api.Domain.Constants;
using cy_api.Domain.Models.Games;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace cy_api.Infrastructure.Data.Configurations;

public class GameConfiguration : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.HasKey(g => g.Id);
        builder.Property(g => g.ManifestKey)
            .IsRequired();
        
        builder.HasOne(g => g.BasicPricePlan)
            .WithMany(b => b.Games)
            .HasForeignKey(g => g.BasicPricePlanId)
            .OnDelete(DeleteBehavior.SetNull);
        
        builder.HasIndex(g => g.Id).IsUnique();
        builder.HasIndex(g => g.ManifestKey).IsUnique();
    }
}