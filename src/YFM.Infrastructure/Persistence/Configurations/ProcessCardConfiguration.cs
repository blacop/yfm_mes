using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YFM.Domain.Entities.MES;

namespace YFM.Infrastructure.Persistence.Configurations;

public class ProcessCardConfiguration : IEntityTypeConfiguration<ProcessCard>
{
    public void Configure(EntityTypeBuilder<ProcessCard> builder)
    {
        builder.ToTable("process_cards");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TenantCode).HasMaxLength(50).IsRequired();
        builder.Property(x => x.CardNo).HasMaxLength(50).IsRequired();
        builder.Property(x => x.MergeNo).HasMaxLength(50);
        builder.Property(x => x.MaterialCode).HasMaxLength(100).IsRequired();
        builder.Property(x => x.MaterialName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Spec).HasMaxLength(200).IsRequired();
        builder.Property(x => x.ProcessRoute).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Workshop).HasMaxLength(100).IsRequired();
        builder.Property(x => x.CardType).HasMaxLength(20).IsRequired();
        builder.HasIndex(x => new { x.TenantCode, x.CardNo }).IsUnique();
        builder.HasIndex(x => new { x.CardType, x.CardDate });
    }
}
