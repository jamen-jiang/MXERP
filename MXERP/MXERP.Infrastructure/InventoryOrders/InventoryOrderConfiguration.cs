using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.InventoryOrders;

namespace MXERP.Infrastructure.InventoryOrders;

/// <summary>
/// 盘点单实体配置
/// </summary>
public sealed class InventoryOrderConfiguration : IEntityTypeConfiguration<InventoryOrder>
{
    /// <summary>
    /// 配置实体
    /// </summary>
    /// <param name="builder">实体构建器</param>
    public void Configure(EntityTypeBuilder<InventoryOrder> builder)
    {
        builder.ToTable("InventoryOrder");
        builder.Property(x => x.Number).HasMaxLength(30);
        builder.Property(x => x.ProductType).HasMaxLength(50);
        builder.Property(x => x.Qty);
        builder.Property(x => x.ProfitQty);
        builder.Property(x => x.LossQty);
        builder.Property(x => x.Status).HasMaxLength(50);
        builder.Property(x => x.FinisherId).IsRequired(false);
        builder.Property(x => x.Finisher).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.FinishedTime).IsRequired(false);
        builder.Property(x => x.CancelerId).IsRequired(false);
        builder.Property(x => x.Canceler).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.CanceledTime).IsRequired(false);
        builder.Property(x => x.Remark).HasMaxLength(500).IsRequired(false);

        builder.HasMany(x => x.InventoryOrderItems)
            .WithOne()
            .HasForeignKey(x => x.InventoryOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.ProductType).HasDatabaseName("IX_InventoryOrder_ProductType");
        builder.HasIndex(x => x.Status).HasDatabaseName("IX_InventoryOrder_Status");

        builder.Navigation(x => x.InventoryOrderItems).AutoInclude();
    }
}
