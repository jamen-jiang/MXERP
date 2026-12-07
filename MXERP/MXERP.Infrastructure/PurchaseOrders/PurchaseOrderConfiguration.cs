using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.PurchaseOrders;

namespace MXERP.Infrastructure.PurchaseOrders;

/// <summary>
/// 采购单实体配置
/// </summary>
public sealed class PurchaseOrderConfiguration : IEntityTypeConfiguration<PurchaseOrder>
{
    /// <summary>
    /// 配置实体
    /// </summary>
    /// <param name="builder">实体构建器</param>
    public void Configure(EntityTypeBuilder<PurchaseOrder> builder)
    {
        builder.ToTable("PurchaseOrder");
        builder.Property(x => x.Number).HasMaxLength(30);
        builder.Property(x => x.ProductType).HasMaxLength(50);
        builder.Property(x => x.RelationType).HasMaxLength(50);
        builder.Property(x => x.PositionId).IsRequired(false);
        builder.Property(x => x.CompanyId);
        builder.Property(x => x.SupplierId);
        builder.Property(x => x.Qty);
        builder.Property(x => x.EnterStockQty);
        builder.Property(x => x.Money).HasPrecision(18, 2);
        builder.Property(x => x.PayMode).HasMaxLength(200).IsRequired(false);
        builder.Property(x => x.DeliveryMode).HasMaxLength(200).IsRequired(false);
        builder.Property(x => x.DeliveryOn).IsRequired(false);
        builder.Property(x => x.Deliveryer).HasMaxLength(50);
        builder.Property(x => x.DeliveryerTelephone).HasMaxLength(50);
        builder.Property(x => x.DeliveryArea).HasMaxLength(50);
        builder.Property(x => x.DeliveryAddress).HasMaxLength(500);
        builder.Property(x => x.Status).HasMaxLength(50);
        builder.Property(x => x.Purpose).HasMaxLength(500).IsRequired(false);
        builder.Property(x => x.Remark).HasMaxLength(500).IsRequired(false);
        builder.Property(x => x.CheckerId).IsRequired(false);
        builder.Property(x => x.Checker).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.CheckedTime).IsRequired(false);
        builder.Property(x => x.FinisherId).IsRequired(false);
        builder.Property(x => x.Finisher).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.FinishedTime).IsRequired(false);
        builder.Property(x => x.CancelerId).IsRequired(false);
        builder.Property(x => x.Canceler).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.CanceledTime).IsRequired(false);

        builder.HasMany(x => x.PurchaseOrderItems)
            .WithOne()
            .HasForeignKey(x => x.PurchaseOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.ProductType).HasDatabaseName("IX_PurchaseOrder_ProductType");
        builder.HasIndex(x => x.RelationType).HasDatabaseName("IX_PurchaseOrder_RelationType");
        builder.HasIndex(x => x.CompanyId).HasDatabaseName("IX_PurchaseOrder_CompanyId");
        builder.HasIndex(x => x.SupplierId).HasDatabaseName("IX_PurchaseOrder_SupplierId");
        builder.HasIndex(x => x.Status).HasDatabaseName("IX_PurchaseOrder_Status");

        builder.Navigation(x => x.PurchaseOrderItems).AutoInclude();
    }
}
