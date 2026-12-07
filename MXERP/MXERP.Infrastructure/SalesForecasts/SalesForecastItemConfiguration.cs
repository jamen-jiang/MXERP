using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.SalesForecasts;

namespace MXERP.Infrastructure.SalesForecasts;

/// <summary>
/// 销售预测产品行实体配置
/// </summary>
public sealed class SalesForecastItemConfiguration : IEntityTypeConfiguration<SalesForecastItem>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SalesForecastItem> builder)
    {
        builder.ToTable("SalesForecastItem");
        builder.Property(x => x.SalesForecastId);
        builder.Property(x => x.SalesCode).HasMaxLength(100);
        builder.Property(x => x.SalesName).HasMaxLength(200);
        builder.Property(x => x.BrandCode).HasMaxLength(50);
        builder.Property(x => x.Type).HasMaxLength(50);
        builder.Property(x => x.Month1Qty);
        builder.Property(x => x.Month2Qty);
        builder.Property(x => x.Month3Qty);
        builder.Property(x => x.Month4Qty);
        builder.Property(x => x.Month5Qty);
        builder.Property(x => x.Month6Qty);
        builder.Ignore(x => x.TotalQty);

        builder.HasIndex(x => x.SalesForecastId).HasDatabaseName("IX_SalesForecastItem_SalesForecastId");
        builder.HasIndex(x => x.SalesCode).HasDatabaseName("IX_SalesForecastItem_SalesCode");
    }
}
