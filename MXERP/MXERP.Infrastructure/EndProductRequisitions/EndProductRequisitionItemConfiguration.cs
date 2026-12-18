using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.EndProductRequisitions;

namespace MXERP.Infrastructure.EndProductRequisitions;

/// <summary>
/// 成品备货申请明细实体配置
/// </summary>
public sealed class EndProductRequisitionItemConfiguration : IEntityTypeConfiguration<EndProductRequisitionItem>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<EndProductRequisitionItem> builder)
    {
        builder.ToTable("EndProductRequisitionItem");
        builder.Property(x => x.EndProductRequisitionId);
        builder.Property(x => x.SpuCode).HasMaxLength(100);
        builder.Property(x => x.SpuDescription).HasMaxLength(200);
        builder.Property(x => x.MinSph);
        builder.Property(x => x.MaxSph);
        builder.Property(x => x.MinCyl);
        builder.Property(x => x.MaxCyl);
        builder.Property(x => x.Month1Qty);
        builder.Property(x => x.Month2Qty);
        builder.Property(x => x.Month3Qty);
        builder.Property(x => x.Month4Qty);
        builder.Property(x => x.Month5Qty);
        builder.Property(x => x.Month6Qty);
        builder.Property(x => x.Price).HasPrecision(18, 2);
        builder.Ignore(x => x.TotalQty);

        builder.HasIndex(x => x.EndProductRequisitionId).HasDatabaseName("IX_EndProductRequisitionItem_EndProductRequisitionId");
        builder.HasIndex(x => x.SpuCode).HasDatabaseName("IX_EndProductRequisitionItem_SpuCode");
    }
}
