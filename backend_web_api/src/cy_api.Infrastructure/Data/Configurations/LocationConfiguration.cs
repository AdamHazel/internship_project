using cy_api.Domain.Models.Locations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace cy_api.Infrastructure.Data.Configurations;

public class LocationConfiguration : IEntityTypeConfiguration<Location>
{
    public void Configure(EntityTypeBuilder<Location> builder)
    {
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Name).IsRequired();
        builder.Property(l => l.Address).IsRequired();
        builder.Property(l => l.City).IsRequired();
        builder.Property(l => l.Country).IsRequired();
        builder.Property(l => l.PostalCode).IsRequired();
        builder.Property(l => l.CreatedAt).IsRequired();
        
        builder.HasIndex(l => l.Id).IsUnique();
        builder.HasIndex(l => l.Name);

        builder.HasOne(l => l.Company)
            .WithMany(c => c.Locations)
            .HasForeignKey(l => l.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}