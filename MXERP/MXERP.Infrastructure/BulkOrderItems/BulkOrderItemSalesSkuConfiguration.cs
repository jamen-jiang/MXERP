using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.BulkOrderItems;
using MXERP.Infrastructure.EFCore.Configurations;

namespace MXERP.Infrastructure.BulkOrderItems;

/// <summary>
/// 批量订单项销售SKU行实体配置
/// </summary>
public sealed class BulkOrderItemSalesSkuConfiguration
    : IEntityTypeConfiguration<BulkOrderItemSalesSku>
{
    /// <summary>
    /// 配置实体
    /// </summary>
    /// <param name="builder">实体构建器</param>
    public void Configure(EntityTypeBuilder<BulkOrderItemSalesSku> builder)
    {
        builder.ToTable("BulkOrderItemRange");
        builder.Property(x => x.BulkOrderItemId);
        builder.Property(x => x.SalesSpuId);
        builder.Property(x => x.Qty);
        builder.Property(x => x.DeductQty);
        builder.Property(x => x.CustomizedQty);
        builder.Property(x => x.LeaveStockQty);
        builder
            .Property(x => x.SpecAttributes)
            .HasSpecAttributeVOJsonConversion()
            .HasColumnName("SpecAttributes")
            .IsRequired(false);
        builder
            .Property(x => x.OtherAttributes)
            .HasSortedDictionaryJsonConversion()
            .HasColumnName("OtherAttributes")
            .IsRequired(false);

        builder
            .HasIndex(x => x.BulkOrderItemId)
            .HasDatabaseName("IX_BulkOrderItemRange_BulkOrderItemId");
    }
}
