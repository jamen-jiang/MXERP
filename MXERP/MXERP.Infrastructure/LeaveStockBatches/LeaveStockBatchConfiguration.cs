using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.LeaveStockBatches;

namespace MXERP.Infrastructure.LeaveStockBatches;

/// <summary>
/// 出库批次配置
/// </summary>
public sealed class LeaveStockBatchConfiguration : IEntityTypeConfiguration<LeaveStockBatch>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<LeaveStockBatch> builder)
    {
        builder.ToTable("LeaveStockBatch");

        builder.Property(x => x.Number).HasMaxLength(30);
        builder.Property(x => x.ProductType).HasMaxLength(50);
        builder.Property(x => x.LeaveStockPlanId).IsRequired(false);
        builder.Property(x => x.PurchaseBatchId).IsRequired(false);
        builder.Property(x => x.PurchaseBatchNumber).HasMaxLength(30).IsRequired(false);
        builder.Property(x => x.RelationType).HasMaxLength(50);
        builder.Property(x => x.RelationId);
        builder.Property(x => x.RelationItemId).IsRequired(false);
        builder.Property(x => x.RelationNumber).HasMaxLength(30);
        builder.Property(x => x.RelationCustomerOrderNumber).HasMaxLength(100).IsRequired(false);
        builder.Property(x => x.RelationCustomerPONumber).HasMaxLength(100).IsRequired(false);
        builder.Property(x => x.RelationOrderRef).HasMaxLength(100).IsRequired(false);
        builder.Property(x => x.DepartmentId).IsRequired(false);
        builder.Property(x => x.StoreId).IsRequired(false);
        builder.Property(x => x.CompanyId);
        builder.Property(x => x.CustomerGroupId);
        builder.Property(x => x.Qty);
        builder.Property(x => x.LeaveStockQty);
        builder.Property(x => x.BillingQty);
        builder.Property(x => x.Status).HasMaxLength(50);
        builder.Property(x => x.IsPrinted);
        builder.Property(x => x.PrinterId).IsRequired(false);
        builder.Property(x => x.Printer).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.PrintedTime).IsRequired(false);
        builder.Property(x => x.FinisherId).IsRequired(false);
        builder.Property(x => x.Finisher).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.FinishedTime).IsRequired(false);
        builder.Property(x => x.CancelerId).IsRequired(false);
        builder.Property(x => x.Canceler).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.CanceledTime).IsRequired(false);
        builder.Property(x => x.Remark).HasMaxLength(500).IsRequired(false);
        builder.Property(x => x.IsThaw);

        builder.HasMany(x => x.LeaveStockBatchItems).WithOne().HasForeignKey(x => x.LeaveStockBatchId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(x => x.LeaveStockBatchWorkSteps).WithOne().HasForeignKey(x => x.LeaveStockBatchId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(x => x.LeaveStockBatchTrackings).WithOne().HasForeignKey(x => x.LeaveStockBatchId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.Number).HasDatabaseName("IX_LeaveStockBatch_Number");
        builder.HasIndex(x => x.ProductType).HasDatabaseName("IX_LeaveStockBatch_ProductType");
        builder.HasIndex(x => x.LeaveStockPlanId).HasDatabaseName("IX_LeaveStockBatch_LeaveStockPlanId");
        builder.HasIndex(x => x.PurchaseBatchId).HasDatabaseName("IX_LeaveStockBatch_PurchaseBatchId");
        builder.HasIndex(x => x.PurchaseBatchNumber).HasDatabaseName("IX_LeaveStockBatch_PurchaseBatchNumber");
        builder.HasIndex(x => x.RelationType).HasDatabaseName("IX_LeaveStockBatch_RelationType");
        builder.HasIndex(x => x.RelationId).HasDatabaseName("IX_LeaveStockBatch_RelationId");
        builder.HasIndex(x => x.RelationItemId).HasDatabaseName("IX_LeaveStockBatch_RelationItemId");
        builder.HasIndex(x => x.RelationNumber).HasDatabaseName("IX_LeaveStockBatch_RelationNumber");
        builder.HasIndex(x => x.DepartmentId).HasDatabaseName("IX_LeaveStockBatch_DepartmentId");
        builder.HasIndex(x => x.StoreId).HasDatabaseName("IX_LeaveStockBatch_StoreId");
        builder.HasIndex(x => x.CompanyId).HasDatabaseName("IX_LeaveStockBatch_CompanyId");
        builder.HasIndex(x => x.CustomerGroupId).HasDatabaseName("IX_LeaveStockBatch_CustomerGroupId");

        builder.Navigation(x => x.LeaveStockBatchItems).AutoInclude();
        builder.Navigation(x => x.LeaveStockBatchWorkSteps).AutoInclude();
        builder.Navigation(x => x.LeaveStockBatchTrackings).AutoInclude();
    }
}
