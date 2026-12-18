using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.EndProductRequisitions;

namespace MXERP.Infrastructure.EndProductRequisitions;

/// <summary>
/// 成品备货申请实体配置
/// </summary>
public sealed class EndProductRequisitionConfiguration : IEntityTypeConfiguration<EndProductRequisition>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<EndProductRequisition> builder)
    {
        builder.ToTable("EndProductRequisition");
        builder.Property(x => x.Number).HasMaxLength(30);
        builder.Property(x => x.DepartmentId);
        builder.Property(x => x.CustomerId);
        builder.Property(x => x.StorageRegion).HasMaxLength(50);
        builder.Property(x => x.Package).HasMaxLength(50);
        builder.Property(x => x.Engraving).HasMaxLength(50);
        builder.Property(x => x.DeliveryTime);
        builder.Property(x => x.LaunchTime);
        builder.Property(x => x.TotalQty);
        builder.Property(x => x.Status).HasMaxLength(50);
        builder.Property(x => x.ApplicationReason).HasMaxLength(500);
        builder.Property(x => x.Remark).HasMaxLength(500).IsRequired(false);

        builder.HasIndex(x => x.StorageRegion).HasDatabaseName("IX_EndProductRequisition_StorageRegion");
        builder.HasIndex(x => x.Status).HasDatabaseName("IX_EndProductRequisition_Status");

        builder.HasMany(x => x.EndProductRequisitionItems)
            .WithOne()
            .HasForeignKey(x => x.EndProductRequisitionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.EndProductRequisitionItems).AutoInclude();
    }
}
