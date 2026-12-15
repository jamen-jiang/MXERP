using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.EnterStockOrders;
using MXERP.Infrastructure.EFCore.Configurations;

namespace MXERP.Infrastructure.EnterStockOrders;

/// <summary>
/// 入库单项配置
/// </summary>
public class EnterStockOrderItemConfiguration : IEntityTypeConfiguration<EnterStockOrderItem>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<EnterStockOrderItem> builder)
    {
        builder.ToTable("EnterStockOrderItem");

        builder.Property(x => x.EnterStockOrderId);
        builder.Property(x => x.OriginalId).IsRequired(false);
        builder.Property(x => x.SpuId);
        builder.Property(x => x.SkuId);
        builder.Property(x => x.WarehouseId);
        builder.Property(x => x.Qty);
        builder.Property(x => x.ReversalQty);
        builder.Property(x => x.Price).HasPrecision(18, 2);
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
            .HasMany(x => x.EnterStockOrderRelations)
            .WithOne()
            .HasForeignKey(x => x.EnterStockOrderItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(x => x.EnterStockOrderId)
            .HasDatabaseName("IX_EnterStockOrderItem_EnterStockOrderId");
        builder.HasIndex(x => x.OriginalId).HasDatabaseName("IX_EnterStockOrderItem_OriginalId");
        builder.HasIndex(x => x.SpuId).HasDatabaseName("IX_EnterStockOrderItem_SpuId");
        builder.HasIndex(x => x.SkuId).HasDatabaseName("IX_EnterStockOrderItem_SkuId");
        builder.HasIndex(x => x.WarehouseId).HasDatabaseName("IX_EnterStockOrderItem_WarehouseId");

        builder.Navigation(x => x.EnterStockOrderRelations).AutoInclude();
    }
}
