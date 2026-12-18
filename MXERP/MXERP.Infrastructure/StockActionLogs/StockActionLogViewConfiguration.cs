using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.StockActionLogs;
using MXERP.Infrastructure.EFCore.Configurations;

namespace MXERP.Infrastructure.StockActionLogs;

/// <summary>
/// 出入库记录视图配置
/// </summary>
public sealed class StockActionLogViewConfiguration : IEntityTypeConfiguration<StockActionLogView>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<StockActionLogView> builder)
    {
        builder.ToView("StockActionLogView");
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
        builder.Property(x => x.SkuId).IsRequired(false);
        builder.Property(x => x.WarehouseId).IsRequired(false);
        builder.Property(x => x.Qty).IsRequired(false);
        builder.Property(x => x.Remark).HasMaxLength(500).IsRequired(false);
        builder.Property(x => x.FinisherId).IsRequired(false);
        builder.Property(x => x.Finisher).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.FinishedTime).IsRequired(false);
        builder.Property(x => x.DegreesType).HasMaxLength(10).IsRequired(false);
        builder
            .Property(x => x.SpecAttributes)
            .HasSpecAttributeVOJsonConversion()
            .HasColumnName("SpecAttributes")
            .IsRequired(false);
    }
}
