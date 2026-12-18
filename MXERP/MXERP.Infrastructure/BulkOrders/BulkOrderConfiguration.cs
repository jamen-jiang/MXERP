using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.BulkOrders;

namespace MXERP.Infrastructure.BulkOrders;

/// <summary>
/// 批量订单实体配置
/// </summary>
public sealed class BulkOrderConfiguration : IEntityTypeConfiguration<BulkOrder>
{
    /// <summary>
    /// 配置实体
    /// </summary>
    /// <param name="builder">实体构建器</param>
    public void Configure(EntityTypeBuilder<BulkOrder> builder)
    {
        builder.ToTable("BulkOrder");
        builder.Property(x => x.Number).HasMaxLength(30);
        builder.Property(x => x.ProductType).HasMaxLength(50);
        builder.Property(x => x.CustomerOrderNumber).HasMaxLength(100);
        builder.Property(x => x.OrderRef).HasMaxLength(100).IsRequired(false);
        builder.Property(x => x.CustomerPONumber).HasMaxLength(100).IsRequired(false);
        builder.Property(x => x.CustomerSerialNumber).HasMaxLength(100).IsRequired(false);
        builder.Property(x => x.StoreId);
        builder.Property(x => x.CustomerGroupId);
        builder.Property(x => x.TransportWay).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.DeliveryOn).IsRequired(false);
        builder.Property(x => x.Status).HasMaxLength(50);
        builder.Property(x => x.PasserId).IsRequired(false);
        builder.Property(x => x.Passer).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.PassedTime).IsRequired(false);
        builder.Property(x => x.FinisherId).IsRequired(false);
        builder.Property(x => x.Finisher).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.FinishedTime).IsRequired(false);
        builder.Property(x => x.CancelerId).IsRequired(false);
        builder.Property(x => x.Canceler).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.CanceledTime).IsRequired(false);
        builder.Property(x => x.Remark).HasMaxLength(500).IsRequired(false);
        builder.Property(x => x.Qty);
        builder.Property(x => x.DeductQty);
        builder.Property(x => x.CustomizedQty);
        builder.Property(x => x.LeaveStockQty);
        builder.Ignore(x => x.IsAssign);
        builder.Ignore(x => x.OweQty);
        builder.Ignore(x => x.NoAssignQty);

        builder.HasIndex(x => x.ProductType).HasDatabaseName("IX_BulkOrder_ProductType");
        builder.HasIndex(x => x.StoreId).HasDatabaseName("IX_BulkOrder_StoreId");
        builder.HasIndex(x => x.CustomerGroupId).HasDatabaseName("IX_BulkOrder_CustomerGroupId");
        builder.HasIndex(x => x.CustomerOrderNumber).HasDatabaseName("IX_BulkOrder_CustomerOrderNumber");
        builder.HasIndex(x => x.TransportWay).HasDatabaseName("IX_BulkOrder_TransportWay");
        builder.HasIndex(x => x.Status).HasDatabaseName("IX_BulkOrder_Status");
    }
}
