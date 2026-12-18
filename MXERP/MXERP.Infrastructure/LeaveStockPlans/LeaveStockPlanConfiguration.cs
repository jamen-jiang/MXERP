using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.LeaveStockPlans;

namespace MXERP.Infrastructure.LeaveStockPlans;

/// <summary>
/// 出库计划配置
/// </summary>
public sealed class LeaveStockPlanConfiguration : IEntityTypeConfiguration<LeaveStockPlan>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<LeaveStockPlan> builder)
    {
        builder.ToTable("LeaveStockPlan");

        builder.Property(x => x.ProductType).HasMaxLength(50);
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
        builder.Property(x => x.Remark).HasMaxLength(500).IsRequired(false);

        builder.HasMany(x => x.LeaveStockPlanItems).WithOne().HasForeignKey(x => x.LeaveStockPlanId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.ProductType).HasDatabaseName("IX_LeaveStockPlan_ProductType");
        builder.HasIndex(x => x.RelationType).HasDatabaseName("IX_LeaveStockPlan_RelationType");
        builder.HasIndex(x => x.RelationId).HasDatabaseName("IX_LeaveStockPlan_RelationId");
        builder.HasIndex(x => x.RelationItemId).HasDatabaseName("IX_LeaveStockPlan_RelationItemId");
        builder.HasIndex(x => x.RelationNumber).HasDatabaseName("IX_LeaveStockPlan_RelationNumber");
        builder.HasIndex(x => x.DepartmentId).HasDatabaseName("IX_LeaveStockPlan_DepartmentId");
        builder.HasIndex(x => x.StoreId).HasDatabaseName("IX_LeaveStockPlan_StoreId");
        builder.HasIndex(x => x.CompanyId).HasDatabaseName("IX_LeaveStockPlan_CompanyId");
        builder.HasIndex(x => x.CustomerGroupId).HasDatabaseName("IX_LeaveStockPlan_CustomerGroupId");

        builder.Navigation(x => x.LeaveStockPlanItems).AutoInclude();
    }
}
