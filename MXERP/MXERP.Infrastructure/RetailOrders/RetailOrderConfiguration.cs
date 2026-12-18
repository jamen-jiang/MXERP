using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.RetailOrders;

namespace MXERP.Infrastructure.RetailOrders;

/// <summary>
/// 散镜订单配置
/// </summary>
public sealed class RetailOrderConfiguration : IEntityTypeConfiguration<RetailOrder>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<RetailOrder> builder)
    {
        builder.ToTable("RetailOrder");

        builder.Property(x => x.Number).HasMaxLength(30);
        builder.Property(x => x.OutArea).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.SequenceNumber).HasMaxLength(100).IsRequired(false);
        builder.Property(x => x.HkNumber).HasColumnName("HKNumber").HasMaxLength(100).IsRequired(false);
        builder.Property(x => x.CustomerOrderNumber).HasMaxLength(100);
        builder.Property(x => x.CustomerPONumber).HasMaxLength(100).IsRequired(false);
        builder.Property(x => x.DocumentaryBarCode).HasMaxLength(100).IsRequired(false);
        builder.Property(x => x.StoreId);
        builder.Property(x => x.CustomerGroupId);
        builder.Property(x => x.OutGood);
        builder.Property(x => x.OutGoodTime).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.Material).HasMaxLength(2).IsRequired(false);
        builder.Property(x => x.Qty);
        builder.Property(x => x.LeaveStockQty);
        builder.Property(x => x.Status).HasMaxLength(50);
        builder.Property(x => x.InvoicePrintOn).IsRequired(false);
        builder.Property(x => x.IsPrinted);
        builder.Property(x => x.Remark).HasMaxLength(500).IsRequired(false);
        builder.Property(x => x.PrinterId).IsRequired(false);
        builder.Property(x => x.Printer).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.PrintedTime).IsRequired(false);
        builder.Property(x => x.CheckerId).IsRequired(false);
        builder.Property(x => x.Checker).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.CheckedTime).IsRequired(false);
        builder.Property(x => x.FinisherId).IsRequired(false);
        builder.Property(x => x.Finisher).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.FinishedTime).IsRequired(false);
        builder.Property(x => x.CancelerId).IsRequired(false);
        builder.Property(x => x.Canceler).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.CanceledTime).IsRequired(false);
        builder.Property(x => x.IsSyncHkoTracking);

        builder.OwnsOne(x => x.Process, process =>
        {
            process.Property(x => x.Coating).HasColumnName("Coating").HasMaxLength(50).IsRequired(false);
            process.Property(x => x.TintingColor).HasColumnName("TintingColor").HasMaxLength(50).IsRequired(false);
            process.Property(x => x.Mirror).HasColumnName("Mirror").HasMaxLength(50).IsRequired(false);
            process.Property(x => x.TintingCode).HasColumnName("TintingCode").HasMaxLength(50).IsRequired(false);
            process.Property(x => x.TintingName).HasColumnName("TintingName").HasMaxLength(50).IsRequired(false);
            process.Property(x => x.Uv).HasColumnName("UV");
            process.Property(x => x.Hard).HasColumnName("Hard");
            process.Property(x => x.Polish).HasColumnName("Polish");
            process.Property(x => x.Auro).HasColumnName("Auro").HasMaxLength(50).IsRequired(false);
            process.Property(x => x.Edge).HasColumnName("Edge").HasMaxLength(50).IsRequired(false);
            process.Property(x => x.SuperHole).HasColumnName("Super").HasMaxLength(50).IsRequired(false);
            process.Property(x => x.Special).HasColumnName("Special").HasMaxLength(50).IsRequired(false);
            process.Property(x => x.SpecialCode).HasColumnName("SpecialCode").HasMaxLength(50).IsRequired(false);
            process.Property(x => x.ZuanKong).HasColumnName("ZuanKong").HasMaxLength(50).IsRequired(false);
            process.Property(x => x.Frame).HasColumnName("Frame").HasMaxLength(50).IsRequired(false);
        });

        builder.HasMany(x => x.RetailOrderItems).WithOne().HasForeignKey(x => x.RetailOrderId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(x => x.RetailOrderTrackings).WithOne().HasForeignKey(x => x.RetailOrderId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.StoreId).HasDatabaseName("IX_RetailOrder_StoreId");
        builder.HasIndex(x => x.CustomerGroupId).HasDatabaseName("IX_RetailOrder_CustomerGroupId");
        builder.HasIndex(x => x.CustomerOrderNumber).HasDatabaseName("IX_RetailOrder_CustomerOrderNumber");
        builder.HasIndex(x => x.Status).HasDatabaseName("IX_RetailOrder_Status");
        builder.HasIndex(x => x.IsSyncHkoTracking).HasDatabaseName("IX_RetailOrder_IsSyncHkoTracking");
        builder.HasIndex(x => new { x.CustomerOrderNumber, x.CustomerPONumber }).IsUnique().HasDatabaseName("UX_RetailOrder_CustomerOrderNumber_CustomerPONumber").HasFilter("[IsDeleted] = 0 AND [Status] <> 'Canceled'");

        builder.Navigation(x => x.RetailOrderItems).AutoInclude();
        builder.Navigation(x => x.RetailOrderTrackings).AutoInclude();
    }
}
