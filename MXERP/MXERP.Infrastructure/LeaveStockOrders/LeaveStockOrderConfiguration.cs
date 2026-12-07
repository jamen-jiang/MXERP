using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.LeaveStockOrders;

namespace MXERP.Infrastructure.LeaveStockOrders;

/// <summary>
/// 出库单配置
/// </summary>
public class LeaveStockOrderConfiguration : IEntityTypeConfiguration<LeaveStockOrder>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<LeaveStockOrder> builder)
    {
        builder.ToTable("LeaveStockOrder");

        builder.Property(x => x.Number).HasMaxLength(30);
        builder.Property(x => x.ProductType).HasMaxLength(50);
        builder.Property(x => x.OriginalId).IsRequired(false);
        builder.Property(x => x.RelationType).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.BusinessType).HasMaxLength(50);
        builder.Property(x => x.Qty);
        builder.Property(x => x.ReversalQty);
        builder.Property(x => x.Status).HasMaxLength(50);
        builder.Property(x => x.Remark).HasMaxLength(500).IsRequired(false);
        builder.Property(x => x.FinisherId).IsRequired(false);
        builder.Property(x => x.Finisher).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.FinishedTime).IsRequired(false);
        builder.Property(x => x.CancelerId).IsRequired(false);
        builder.Property(x => x.Canceler).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.CanceledTime).IsRequired(false);

        builder.HasMany(x => x.LeaveStockOrderItems)
            .WithOne()
            .HasForeignKey(x => x.LeaveStockOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.ProductType).HasDatabaseName("IX_LeaveStockOrder_ProductType");
        builder.HasIndex(x => x.OriginalId).HasDatabaseName("IX_LeaveStockOrder_OriginalId");
        builder.HasIndex(x => x.RelationType).HasDatabaseName("IX_LeaveStockOrder_RelationType");
        builder.HasIndex(x => x.BusinessType).HasDatabaseName("IX_LeaveStockOrder_BusinessType");
        builder.HasIndex(x => x.Status).HasDatabaseName("IX_LeaveStockOrder_Status");

        builder.Navigation(x => x.LeaveStockOrderItems).AutoInclude();
    }
}
