using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.PurchasePlans;
using MXERP.Infrastructure.EFCore.Configurations;

namespace MXERP.Infrastructure.PurchasePlans;

/// <summary>
/// 采购计划项配置
/// </summary>
public sealed class PurchasePlanItemConfiguration : IEntityTypeConfiguration<PurchasePlanItem>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<PurchasePlanItem> builder)
    {
        builder.ToTable("PurchasePlanItem");

        builder.Property(x => x.PurchasePlanId);
        builder.Property(x => x.RelationItemId);
        builder.Property(x => x.SalesSpuId).IsRequired(false);
        builder.Property(x => x.SalesSpuCode).HasMaxLength(100).IsRequired(false);
        builder.Property(x => x.CustomerSpuId).IsRequired(false);
        builder.Property(x => x.CustomerSpuCode).HasMaxLength(100).IsRequired(false);
        builder.Property(x => x.SpuId);
        builder.Property(x => x.SkuId);
        builder.Property(x => x.WarehouseId);
        builder.Property(x => x.Qty);
        builder
            .Property(x => x.SpecAttributes)
            .HasSpecAttributeVOJsonConversion()
            .HasColumnName("SpecAttributes")
            .IsRequired(false);
        builder
            .Property(x => x.OtherAttributes)
            .HasSortedDictionaryJsonConversion()
            .HasColumnName("OtherAttributes")
            .IsRequired(false);

        builder
            .HasIndex(x => x.PurchasePlanId)
            .HasDatabaseName("IX_PurchasePlanItem_PurchasePlanId");
        builder
            .HasIndex(x => x.RelationItemId)
            .HasDatabaseName("IX_PurchasePlanItem_RelationItemId");
        builder.HasIndex(x => x.SalesSpuId).HasDatabaseName("IX_PurchasePlanItem_SalesSpuId");
        builder.HasIndex(x => x.SalesSpuCode).HasDatabaseName("IX_PurchasePlanItem_SalesSpuCode");
        builder.HasIndex(x => x.CustomerSpuId).HasDatabaseName("IX_PurchasePlanItem_CustomerSpuId");
        builder
            .HasIndex(x => x.CustomerSpuCode)
            .HasDatabaseName("IX_PurchasePlanItem_CustomerSpuCode");
        builder.HasIndex(x => x.SpuId).HasDatabaseName("IX_PurchasePlanItem_SpuId");
        builder.HasIndex(x => x.SkuId).HasDatabaseName("IX_PurchasePlanItem_SkuId");
        builder.HasIndex(x => x.WarehouseId).HasDatabaseName("IX_PurchasePlanItem_WarehouseId");
    }
}
