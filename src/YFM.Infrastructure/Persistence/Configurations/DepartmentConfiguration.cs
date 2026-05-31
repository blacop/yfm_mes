using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YFM.Domain.Entities.Organization;

namespace YFM.Infrastructure.Persistence.Configurations;

public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("departments");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.TenantCode).HasMaxLength(50).IsRequired();
        builder.Property(x => x.OrgCode).HasMaxLength(50).IsRequired();
        builder.Property(x => x.OrgName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Code).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.Property(x => x.AltName).HasMaxLength(100);

        builder.HasIndex(x => new { x.TenantCode, x.Code }).IsUnique();

        builder.HasOne(x => x.Parent)
               .WithMany(x => x.Children)
               .HasForeignKey(x => x.ParentId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
