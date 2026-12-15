using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.LeaveStockOrders;
using MXERP.Infrastructure.EFCore.Configurations;

namespace MXERP.Infrastructure.LeaveStockOrders;

/// <summary>
/// 出库单项配置
/// </summary>
public class LeaveStockOrderItemConfiguration : IEntityTypeConfiguration<LeaveStockOrderItem>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<LeaveStockOrderItem> builder)
    {
        builder.ToTable("LeaveStockOrderItem");

        builder.Property(x => x.LeaveStockOrderId);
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
            .HasMany(x => x.LeaveStockOrderRelations)
            .WithOne()
            .HasForeignKey(x => x.LeaveStockOrderItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(x => x.LeaveStockOrderId)
            .HasDatabaseName("IX_LeaveStockOrderItem_LeaveStockOrderId");
        builder.HasIndex(x => x.OriginalId).HasDatabaseName("IX_LeaveStockOrderItem_OriginalId");
        builder.HasIndex(x => x.SpuId).HasDatabaseName("IX_LeaveStockOrderItem_SpuId");
        builder.HasIndex(x => x.SkuId).HasDatabaseName("IX_LeaveStockOrderItem_SkuId");
        builder.HasIndex(x => x.WarehouseId).HasDatabaseName("IX_LeaveStockOrderItem_WarehouseId");

        builder.Navigation(x => x.LeaveStockOrderRelations).AutoInclude();
    }
}
