using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.StockActionLogs;

namespace MXERP.Infrastructure.EFCore.Configurations;

/// <summary>
/// 出入库记录视图配置
/// </summary>
public sealed class StockActionLogViewConfiguration : IEntityTypeConfiguration<StockActionLogView>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<StockActionLogView> builder)
    {
        builder.ToView("StockActionLogView");
        builder.HasNoKey();

        builder.Property(x => x.ProductType).HasMaxLength(50);
        builder.Property(x => x.StockActionOrderType).HasMaxLength(50);
        builder.Property(x => x.StockActionOrderNumber).HasMaxLength(30);
        builder.Property(x => x.RelationType).HasMaxLength(50);
        builder.Property(x => x.BusinessType).HasMaxLength(50);
        builder.Property(x => x.SkuAttributes).HasSortedDictionaryJsonConversion().HasColumnName("SkuAttributes");
        builder.Property(x => x.Remark).HasMaxLength(500);
        builder.Property(x => x.FinishedByName).HasMaxLength(50);
        builder.Property(x => x.DegreesType).HasMaxLength(10);
    }
}
