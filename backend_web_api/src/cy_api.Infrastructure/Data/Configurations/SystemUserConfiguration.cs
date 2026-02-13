using cy_api.Domain.Models.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace cy_api.Infrastructure.Data.Configurations;

public class SystemUserConfiguration : IEntityTypeConfiguration<SystemUser>
{
    public void Configure(EntityTypeBuilder<SystemUser> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.ExternalId)
            .IsRequired();
        
        builder.HasIndex(s => s.ExternalId).IsUnique();
    }
}