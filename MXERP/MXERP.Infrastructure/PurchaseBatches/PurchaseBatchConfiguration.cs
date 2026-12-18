using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.PurchaseBatches;

namespace MXERP.Infrastructure.PurchaseBatches;

/// <summary>
/// 采购批次实体配置
/// </summary>
public sealed class PurchaseBatchConfiguration : IEntityTypeConfiguration<PurchaseBatch>
{
    /// <summary>
    /// 配置实体
    /// </summary>
    /// <param name="builder">实体构建器</param>
    public void Configure(EntityTypeBuilder<PurchaseBatch> builder)
    {
        builder.ToTable("PurchaseBatch");
        builder.Property(x => x.Number).HasMaxLength(30);
        builder.Property(x => x.ProductType).HasMaxLength(50);
        builder.Property(x => x.PurchaseOrderNumber).HasMaxLength(200).IsRequired(false);
        builder.Property(x => x.PurchasePlanId).IsRequired(false);
        builder.Property(x => x.RelationType).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.RelationId).IsRequired(false);
        builder.Property(x => x.RelationItemId).IsRequired(false);
        builder.Property(x => x.RelationNumber).HasMaxLength(30).IsRequired(false);
        builder.Property(x => x.RelationCustomerOrderNumber).HasMaxLength(100).IsRequired(false);
        builder.Property(x => x.RelationCustomerPONumber).HasMaxLength(100).IsRequired(false);
        builder.Property(x => x.RelationOrderRef).HasMaxLength(100).IsRequired(false);
        builder.Property(x => x.DepartmentId).IsRequired(false);
        builder.Property(x => x.StoreId).IsRequired(false);
        builder.Property(x => x.CompanyId);
        builder.Property(x => x.CustomerGroupId);
        builder.Property(x => x.Qty);
        builder.Property(x => x.PurchaseQty);
        builder.Property(x => x.LeaveStockQty);
        builder.Property(x => x.Status).HasMaxLength(50);
        builder.Property(x => x.Remark).HasMaxLength(500).IsRequired(false);
        builder.Property(x => x.FinisherId).IsRequired(false);
        builder.Property(x => x.Finisher).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.FinishedTime).IsRequired(false);
        builder.Property(x => x.CancelerId).IsRequired(false);
        builder.Property(x => x.Canceler).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.CanceledTime).IsRequired(false);

        builder.HasMany(x => x.PurchaseBatchItems)
            .WithOne()
            .HasForeignKey(x => x.PurchaseBatchId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.ProductType).HasDatabaseName("IX_PurchaseBatch_ProductType");
        builder.HasIndex(x => x.RelationType).HasDatabaseName("IX_PurchaseBatch_RelationType");
        builder.HasIndex(x => x.RelationId).HasDatabaseName("IX_PurchaseBatch_RelationId");
        builder.HasIndex(x => x.RelationItemId).HasDatabaseName("IX_PurchaseBatch_RelationItemId");
        builder.HasIndex(x => x.RelationNumber).HasDatabaseName("IX_PurchaseBatch_RelationNumber");
        builder.HasIndex(x => x.DepartmentId).HasDatabaseName("IX_PurchaseBatch_DepartmentId");
        builder.HasIndex(x => x.StoreId).HasDatabaseName("IX_PurchaseBatch_StoreId");
        builder.HasIndex(x => x.CompanyId).HasDatabaseName("IX_PurchaseBatch_CompanyId");
        builder.HasIndex(x => x.CustomerGroupId).HasDatabaseName("IX_PurchaseBatch_CustomerGroupId");

        builder.Navigation(x => x.PurchaseBatchItems).AutoInclude();
    }
}
