using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.SemiProductRequisitions;

namespace MXERP.Infrastructure.SemiProductRequisitions;

/// <summary>
/// 半成品备货申请明细实体配置
/// </summary>
public sealed class SemiProductRequisitionItemConfiguration : IEntityTypeConfiguration<SemiProductRequisitionItem>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SemiProductRequisitionItem> builder)
    {
        builder.ToTable("SemiProductRequisitionItem");
        builder.Property(x => x.SemiProductRequisitionId);
        builder.Property(x => x.SalesCode).HasMaxLength(100);
        builder.Property(x => x.Qty);
        builder.Property(x => x.ForecastQty);

        builder.HasIndex(x => x.SemiProductRequisitionId).HasDatabaseName("IX_SemiProductRequisitionItem_SemiProductRequisitionId");
        builder.HasIndex(x => x.SalesCode).HasDatabaseName("IX_SemiProductRequisitionItem_SalesCode");

        builder.HasMany(x => x.Skus)
            .WithOne()
            .HasForeignKey(x => x.SemiProductRequisitionItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Skus).AutoInclude();
    }
}
