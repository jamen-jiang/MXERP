using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.SpuStocks;

namespace MXERP.Infrastructure.EFCore.Configurations;

/// <summary>
/// Spu 库存视图配置
/// </summary>
public sealed class SpuStockViewConfiguration : IEntityTypeConfiguration<SpuStockView>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SpuStockView> builder)
    {
        builder.ToView("SpuStockView");
        builder.HasNoKey();

        builder.Property(x => x.ProductType).HasMaxLength(50);
    }
}
