using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Infrastructure.EFCore.Configurations;

namespace MXERP.Infrastructure.LeaveStockBatches;

/// <summary>
/// 出库批次项配置
/// </summary>
public sealed class LeaveStockBatchItemConfiguration : IEntityTypeConfiguration<LeaveStockBatchItem>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<LeaveStockBatchItem> builder)
    {
        builder.ToTable("LeaveStockBatchItem");

        builder.Property(x => x.LeaveStockBatchId);
        builder.Property(x => x.PurchaseBatchItemId).IsRequired(false);
        builder.Property(x => x.RelationItemId);
        builder.Property(x => x.SalesSpuId).IsRequired(false);
        builder.Property(x => x.SalesSpuCode).HasMaxLength(100).IsRequired(false);
        builder.Property(x => x.CustomerSpuId).IsRequired(false);
        builder.Property(x => x.CustomerSpuCode).HasMaxLength(100).IsRequired(false);
        builder.Property(x => x.SpuId);
        builder.Property(x => x.SkuId);
        builder.Property(x => x.WarehouseId);
        builder.Property(x => x.Qty);
        builder.Property(x => x.LeaveStockQty);
        builder.Property(x => x.BillingQty);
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
            .HasIndex(x => x.LeaveStockBatchId)
            .HasDatabaseName("IX_LeaveStockBatchItem_LeaveStockBatchId");
        builder
            .HasIndex(x => x.PurchaseBatchItemId)
            .HasDatabaseName("IX_LeaveStockBatchItem_PurchaseBatchItemId");
        builder
            .HasIndex(x => x.RelationItemId)
            .HasDatabaseName("IX_LeaveStockBatchItem_RelationItemId");
        builder.HasIndex(x => x.SalesSpuId).HasDatabaseName("IX_LeaveStockBatchItem_SalesSpuId");
        builder
            .HasIndex(x => x.SalesSpuCode)
            .HasDatabaseName("IX_LeaveStockBatchItem_SalesSpuCode");
        builder
            .HasIndex(x => x.CustomerSpuId)
            .HasDatabaseName("IX_LeaveStockBatchItem_CustomerSpuId");
        builder
            .HasIndex(x => x.CustomerSpuCode)
            .HasDatabaseName("IX_LeaveStockBatchItem_CustomerSpuCode");
        builder.HasIndex(x => x.SpuId).HasDatabaseName("IX_LeaveStockBatchItem_SpuId");
        builder.HasIndex(x => x.SkuId).HasDatabaseName("IX_LeaveStockBatchItem_SkuId");
        builder.HasIndex(x => x.WarehouseId).HasDatabaseName("IX_LeaveStockBatchItem_WarehouseId");
    }
}
