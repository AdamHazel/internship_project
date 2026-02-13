using cy_api.Domain.Models.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace cy_api.Infrastructure.Data.Configurations;

public class CompanyAdminConfiguration : IEntityTypeConfiguration<CompanyAdmin>
{
    public void Configure(EntityTypeBuilder<CompanyAdmin> builder)
    {
        builder.HasKey(ca => new {ca.CompanyId, ca.UserId});
        builder.HasOne(a => a.Company)
            .WithMany(co => co.CompanyAdmins)
            .HasForeignKey(a => a.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(ca => ca.User)
            .WithMany(u => u.CompanyAdmins)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}