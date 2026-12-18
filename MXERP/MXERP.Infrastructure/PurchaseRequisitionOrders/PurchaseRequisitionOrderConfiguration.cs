using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.PurchaseRequisitionOrders;

namespace MXERP.Infrastructure.PurchaseRequisitionOrders;

/// <summary>
/// 申购单实体配置
/// </summary>
public sealed class PurchaseRequisitionOrderConfiguration : IEntityTypeConfiguration<PurchaseRequisitionOrder>
{
    /// <summary>
    /// 配置实体
    /// </summary>
    /// <param name="builder">实体构建器</param>
    public void Configure(EntityTypeBuilder<PurchaseRequisitionOrder> builder)
    {
        builder.ToTable("PurchaseRequisitionOrder");
        builder.Property(x => x.Number).HasMaxLength(30);
        builder.Property(x => x.DepartmentId);
        builder.Property(x => x.CompanyId);
        builder.Property(x => x.Qty);
        builder.Property(x => x.DeductQty);
        builder.Property(x => x.CustomizedQty);
        builder.Property(x => x.LeaveStockQty);
        builder.Ignore(x => x.OweQty);
        builder.Ignore(x => x.NoAssignQty);
        builder.Property(x => x.Status).HasMaxLength(50);
        builder.Property(x => x.Remark).HasMaxLength(500).IsRequired(false);
        builder.Property(x => x.CommitterId).IsRequired(false);
        builder.Property(x => x.Committer).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.CommittedTime).IsRequired(false);
        builder.Property(x => x.CheckerId).IsRequired(false);
        builder.Property(x => x.Checker).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.CheckedTime).IsRequired(false);
        builder.Property(x => x.FinisherId).IsRequired(false);
        builder.Property(x => x.Finisher).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.FinishedTime).IsRequired(false);
        builder.Property(x => x.CancelerId).IsRequired(false);
        builder.Property(x => x.Canceler).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.CanceledTime).IsRequired(false);

        builder.HasMany(x => x.PurchaseRequisitionOrderItems)
            .WithOne()
            .HasForeignKey(x => x.PurchaseRequisitionOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.DepartmentId).HasDatabaseName("IX_PurchaseRequisitionOrder_DepartmentId");
        builder.HasIndex(x => x.CompanyId).HasDatabaseName("IX_PurchaseRequisitionOrder_CompanyId");
        builder.HasIndex(x => x.Status).HasDatabaseName("IX_PurchaseRequisitionOrder_Status");

        builder.Navigation(x => x.PurchaseRequisitionOrderItems).AutoInclude();
    }
}
