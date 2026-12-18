using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.PurchaseOrders;
using MXERP.Infrastructure.EFCore.Configurations;

namespace MXERP.Infrastructure.PurchaseOrders;

/// <summary>
/// 采购单项实体配置
/// </summary>
public sealed class PurchaseOrderItemConfiguration : IEntityTypeConfiguration<PurchaseOrderItem>
{
    /// <summary>
    /// 配置实体
    /// </summary>
    /// <param name="builder">实体构建器</param>
    public void Configure(EntityTypeBuilder<PurchaseOrderItem> builder)
    {
        builder.ToTable("PurchaseOrderItem");
        builder.Property(x => x.PurchaseOrderId);
        builder.Property(x => x.SpuId);
        builder.Property(x => x.SkuId);
        builder.Property(x => x.WarehouseId);
        builder.Property(x => x.Qty);
        builder.Property(x => x.EnterStockQty);
        builder.Ignore(x => x.OweQty);
        builder.Property(x => x.Price).HasPrecision(18, 2).IsRequired(false);
        builder.Property(x => x.TaxRate).HasPrecision(18, 2).IsRequired(false);
        builder.Property(x => x.Discount).IsRequired(false);
        builder.Property(x => x.Money).HasPrecision(18, 2);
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
            .HasMany(x => x.PurchaseOrderRelations)
            .WithOne()
            .HasForeignKey(x => x.PurchaseOrderItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(x => x.PurchaseOrderId)
            .HasDatabaseName("IX_PurchaseOrderItem_PurchaseOrderId");
        builder.HasIndex(x => x.SpuId).HasDatabaseName("IX_PurchaseOrderItem_SpuId");
        builder.HasIndex(x => x.SkuId).HasDatabaseName("IX_PurchaseOrderItem_SkuId");
        builder.HasIndex(x => x.WarehouseId).HasDatabaseName("IX_PurchaseOrderItem_WarehouseId");

        builder.Navigation(x => x.PurchaseOrderRelations).AutoInclude();
    }
}
