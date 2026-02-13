using cy_api.Domain.Models.Games;
using cy_api.Domain.Models.Price_Plans;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace cy_api.Infrastructure.Data.Configurations;

public class BasicPricePlanConfiguration : IEntityTypeConfiguration<BasicPricePlan>
{
    public void Configure(EntityTypeBuilder<BasicPricePlan> builder)
    {
        builder.HasKey(b => b.Id);
        builder.Property(b => b.PricePlanName).IsRequired();
        
        builder.HasIndex(b => b.PricePlanName).IsUnique();
    }
}