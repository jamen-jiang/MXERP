using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.LeaveStockBatches;

namespace MXERP.Infrastructure.LeaveStockBatches;

/// <summary>
/// 出库批次工序配置
/// </summary>
public sealed class LeaveStockBatchWorkStepConfiguration
    : IEntityTypeConfiguration<LeaveStockBatchWorkStep>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<LeaveStockBatchWorkStep> builder)
    {
        builder.ToTable("LeaveStockBatchWorkStep");

        builder.Property(x => x.LeaveStockBatchId);
        builder.Property(x => x.WorkStepId);

        builder
            .HasIndex(x => x.LeaveStockBatchId)
            .HasDatabaseName("IX_LeaveStockBatchWorkStep_LeaveStockBatchId");
        builder
            .HasIndex(x => x.WorkStepId)
            .HasDatabaseName("IX_LeaveStockBatchWorkStep_WorkStepId");
    }
}
