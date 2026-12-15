using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.InventoryOrders;
using MXERP.Infrastructure.EFCore.Configurations;

namespace MXERP.Infrastructure.InventoryOrders;

/// <summary>
/// 盘点单详情实体配置
/// </summary>
public sealed class InventoryOrderItemConfiguration : IEntityTypeConfiguration<InventoryOrderItem>
{
    /// <summary>
    /// 配置实体
    /// </summary>
    /// <param name="builder">实体构建器</param>
    public void Configure(EntityTypeBuilder<InventoryOrderItem> builder)
    {
        builder.ToTable("InventoryOrderItem");
        builder.Property(x => x.InventoryOrderId);
        builder.Property(x => x.SpuId);
        builder.Property(x => x.SkuId);
        builder.Property(x => x.WarehouseId);
        builder.Property(x => x.Qty);
        builder.Property(x => x.ProfitQty);
        builder.Property(x => x.LossQty);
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
            .HasIndex(x => x.InventoryOrderId)
            .HasDatabaseName("IX_InventoryOrderItem_InventoryOrderId");
        builder.HasIndex(x => x.SpuId).HasDatabaseName("IX_InventoryOrderItem_SpuId");
        builder.HasIndex(x => x.SkuId).HasDatabaseName("IX_InventoryOrderItem_SkuId");
        builder.HasIndex(x => x.WarehouseId).HasDatabaseName("IX_InventoryOrderItem_WarehouseId");
    }
}
