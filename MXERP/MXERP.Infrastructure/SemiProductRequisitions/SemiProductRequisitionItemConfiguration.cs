using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.SemiProductRequisitions;

namespace MXERP.Infrastructure.SemiProductRequisitions;

/// <summary>
/// 半成品采购申请明细实体配置
/// </summary>
public sealed class SemiProductRequisitionItemConfiguration : IEntityTypeConfiguration<SemiProductRequisitionItem>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SemiProductRequisitionItem> builder)
    {
        builder.ToTable("SemiProductRequisitionItem");
        builder.Property(x => x.SemiProductRequisitionId);
        builder.Property(x => x.SemiFinishCode).HasMaxLength(60);
        builder.Property(x => x.Diameter);
        builder.Property(x => x.Base);
        builder.Property(x => x.SupplierId);
        builder.Property(x => x.Forecast);
        builder.Property(x => x.RequisitionNumber).HasMaxLength(60);
        builder.Property(x => x.Price).HasPrecision(18, 2);

        builder.HasIndex(x => x.SemiProductRequisitionId).HasDatabaseName("IX_SemiProductRequisitionItem_SemiProductRequisitionId");
    }
}
