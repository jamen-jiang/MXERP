using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.SpuStockActionLogs;

namespace MXERP.Infrastructure.SpuStockActionLogs;

/// <summary>
/// Spu 出入库记录视图配置
/// </summary>
public sealed class SpuStockActionLogViewConfiguration
    : IEntityTypeConfiguration<SpuStockActionLogView>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SpuStockActionLogView> builder)
    {
        builder.ToView("SpuStockActionLogView");
        builder.HasNoKey();

        builder.Property(x => x.ProductType).HasMaxLength(50);
        builder.Property(x => x.StockActionOrderType).HasMaxLength(50);
        builder.Property(x => x.StockActionOrderId);
        builder.Property(x => x.StockActionOrderNumber).HasMaxLength(30);
        builder.Property(x => x.RelationType).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.BusinessType).HasMaxLength(50);
        builder.Property(x => x.StoreId).IsRequired(false);
        builder.Property(x => x.CustomerGroupId).IsRequired(false);
        builder.Property(x => x.SpuId).IsRequired(false);
        builder.Property(x => x.WarehouseId).IsRequired(false);
        builder.Property(x => x.Qty).IsRequired(false);
        builder.Property(x => x.Remark).HasMaxLength(500).IsRequired(false);
        builder.Property(x => x.FinisherId).IsRequired(false);
        builder.Property(x => x.Finisher).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.FinishedTime).IsRequired(false);
    }
}
