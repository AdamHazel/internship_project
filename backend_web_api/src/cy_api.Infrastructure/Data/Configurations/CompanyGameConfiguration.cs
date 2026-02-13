using cy_api.Domain.Models.Company;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace cy_api.Infrastructure.Data.Configurations;

public class CompanyGameConfiguration : IEntityTypeConfiguration<CompanyGame>
{
    public void Configure(EntityTypeBuilder<CompanyGame> builder)
    {
        builder.HasKey(cg => new {cg.CompanyId, cg.GameId});
        
        builder.HasOne(cg => cg.Company)
            .WithMany(c => c.CompanyGames)
            .HasForeignKey(cg => cg.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(cg => cg.Game)
            .WithMany(g => g.CompanyGames)
            .HasForeignKey(cg => cg.GameId)
            .OnDelete(DeleteBehavior.Cascade);
    }
    
}