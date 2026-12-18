using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.SemiProductRequisitions;

namespace MXERP.Infrastructure.SemiProductRequisitions;

/// <summary>
/// 半成品采购申请实体配置
/// </summary>
public sealed class SemiProductRequisitionConfiguration : IEntityTypeConfiguration<SemiProductRequisition>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SemiProductRequisition> builder)
    {
        builder.ToTable("SemiProductRequisition");
        builder.Property(x => x.Number).HasMaxLength(30);
        builder.Property(x => x.SalesForecastId);
        builder.Property(x => x.SalesForecastNumber).HasMaxLength(30);
        builder.Property(x => x.CustomerId);
        builder.Property(x => x.StorageRegion).HasMaxLength(50);
        builder.Property(x => x.DeliveryTime);
        builder.Property(x => x.Qty);
        builder.Property(x => x.ForecastQty);
        builder.Property(x => x.Status).HasMaxLength(50);
        builder.Property(x => x.ApplicationReason).HasMaxLength(1000).IsRequired(false);
        builder.Property(x => x.Remark).HasMaxLength(500).IsRequired(false);
        builder.Property(x => x.ApplicationDepartmentId);
        builder.Property(x => x.ApplicantId);
        builder.Property(x => x.Applicant).HasMaxLength(40);
        builder.Property(x => x.ApplicationTime);

        builder.HasIndex(x => x.SalesForecastId).HasDatabaseName("IX_SemiProductRequisition_SalesForecastId");
        builder.HasIndex(x => x.StorageRegion).HasDatabaseName("IX_SemiProductRequisition_StorageRegion");
        builder.HasIndex(x => x.Status).HasDatabaseName("IX_SemiProductRequisition_Status");

        builder.HasMany(x => x.SemiProductRequisitionItems)
            .WithOne()
            .HasForeignKey(x => x.SemiProductRequisitionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.SemiProductRequisitionItems).AutoInclude();
    }
}
