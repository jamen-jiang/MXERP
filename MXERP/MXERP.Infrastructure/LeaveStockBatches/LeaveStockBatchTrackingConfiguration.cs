using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.LeaveStockBatches;

namespace MXERP.Infrastructure.LeaveStockBatches;

/// <summary>
/// 出库批次跟踪配置
/// </summary>
public sealed class LeaveStockBatchTrackingConfiguration
    : IEntityTypeConfiguration<LeaveStockBatchTracking>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<LeaveStockBatchTracking> builder)
    {
        builder.ToTable("LeaveStockBatchTracking");

        builder.Property(x => x.LeaveStockBatchId);
        builder.Property(x => x.Reason).HasMaxLength(500).IsRequired(false);
        builder.Property(x => x.WorkStepId).IsRequired(false);
        builder.Property(x => x.EmployeeId);
        builder.Property(x => x.OutDepartmentId);
        builder.Property(x => x.InDepartmentId);

        builder
            .HasIndex(x => x.LeaveStockBatchId)
            .HasDatabaseName("IX_LeaveStockBatchTracking_LeaveStockBatchId");
        builder
            .HasIndex(x => x.WorkStepId)
            .HasDatabaseName("IX_LeaveStockBatchTracking_WorkStepId");
        builder
            .HasIndex(x => x.EmployeeId)
            .HasDatabaseName("IX_LeaveStockBatchTracking_EmployeeId");
        builder
            .HasIndex(x => x.OutDepartmentId)
            .HasDatabaseName("IX_LeaveStockBatchTracking_OutDepartmentId");
        builder
            .HasIndex(x => x.InDepartmentId)
            .HasDatabaseName("IX_LeaveStockBatchTracking_InDepartmentId");
    }
}
