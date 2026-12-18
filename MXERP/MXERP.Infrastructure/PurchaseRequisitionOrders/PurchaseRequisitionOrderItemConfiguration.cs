using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.PurchaseRequisitionOrders;

namespace MXERP.Infrastructure.PurchaseRequisitionOrders;

/// <summary>
/// 申购单项实体配置
/// </summary>
public sealed class PurchaseRequisitionOrderItemConfiguration
    : IEntityTypeConfiguration<PurchaseRequisitionOrderItem>
{
    /// <summary>
    /// 配置实体
    /// </summary>
    /// <param name="builder">实体构建器</param>
    public void Configure(EntityTypeBuilder<PurchaseRequisitionOrderItem> builder)
    {
        builder.ToTable("PurchaseRequisitionOrderItem");
        builder.Property(x => x.PurchaseRequisitionOrderId);
        builder.Property(x => x.SpuId);
        builder.Property(x => x.SkuId);
        builder.Property(x => x.IsFirst);
        builder.Property(x => x.Qty);
        builder.Property(x => x.DeductQty);
        builder.Property(x => x.CustomizedQty);
        builder.Property(x => x.LeaveStockQty);
        builder.Ignore(x => x.OweQty);
        builder.Ignore(x => x.NoAssignQty);
        builder.Ignore(x => x.IsAssign);
        builder.Property(x => x.WeeklyUsage);
        builder.Property(x => x.CurrentQty);
        builder.Property(x => x.Purpose).HasMaxLength(500);
        builder.Property(x => x.MustDeliveryOn);
        builder.Property(x => x.DeliveryAddress).HasMaxLength(500).IsRequired(false);
        builder.Property(x => x.DeliveryOn).IsRequired(false);
        builder.Property(x => x.Remark).HasMaxLength(500).IsRequired(false);

        builder
            .HasIndex(x => x.PurchaseRequisitionOrderId)
            .HasDatabaseName("IX_PurchaseRequisitionOrderItem_PurchaseRequisitionOrderId");
        builder.HasIndex(x => x.SpuId).HasDatabaseName("IX_PurchaseRequisitionOrderItem_SpuId");
        builder.HasIndex(x => x.SkuId).HasDatabaseName("IX_PurchaseRequisitionOrderItem_SkuId");
    }
}
