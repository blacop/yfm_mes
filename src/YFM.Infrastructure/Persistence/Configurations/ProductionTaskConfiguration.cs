using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YFM.Domain.Entities.MES;

namespace YFM.Infrastructure.Persistence.Configurations;

public class ProductionTaskConfiguration : IEntityTypeConfiguration<ProductionTask>
{
    public void Configure(EntityTypeBuilder<ProductionTask> builder)
    {
        builder.ToTable("production_tasks");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TenantCode).HasMaxLength(50).IsRequired();
        builder.Property(x => x.ProcessCardNo).HasMaxLength(50).IsRequired();
        builder.Property(x => x.TaskStatus).HasMaxLength(20).IsRequired();
        builder.Property(x => x.MaterialName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Spec).HasMaxLength(200).IsRequired();
        builder.Property(x => x.MaterialCode).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Process).HasMaxLength(100).IsRequired();
        builder.Property(x => x.InspectionStatus).HasMaxLength(20).IsRequired();
        builder.Property(x => x.Department).HasMaxLength(100);
        builder.Property(x => x.Machine).HasMaxLength(50);
        builder.HasIndex(x => new { x.TenantCode, x.ProcessCardNo });
        builder.HasIndex(x => x.TaskStatus);
    }
}
