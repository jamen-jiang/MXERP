using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.Stocks;

using MXERP.Infrastructure.EFCore.Configurations;

namespace MXERP.Infrastructure.Stocks;

/// <summary>
/// 库存配置
/// </summary>
public sealed class StockConfiguration : IEntityTypeConfiguration<Stock>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Stock> builder)
    {
        builder.ToTable("Stock");

        builder.Property(x => x.ProductType).HasMaxLength(50);
        builder.Property(x => x.SpuId);
        builder.Property(x => x.SkuId);
        builder.Property(x => x.WarehouseId);
        builder.Property(x => x.Qty);
        builder.Property(x => x.FreezeQty);
        builder.Property(x => x.UpperLimitQty);
        builder.Property(x => x.LowerLimitQty);
        builder.Property(x => x.SpecAttributes).HasSpecAttributeVOJsonConversion().HasColumnName("SpecAttributes").IsRequired(false);

        builder.HasIndex(x => x.ProductType).HasDatabaseName("IX_Stock_ProductType");
        builder.HasIndex(x => x.SpuId).HasDatabaseName("IX_Stock_SpuId");
        builder.HasIndex(x => x.SkuId).HasDatabaseName("IX_Stock_SkuId");
        builder.HasIndex(x => x.WarehouseId).HasDatabaseName("IX_Stock_WarehouseId");
    }
}
