using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.SalesForecasts;

namespace MXERP.Infrastructure.SalesForecasts;

/// <summary>
/// 销售预测实体配置(表头)
/// </summary>
public sealed class SalesForecastConfiguration : IEntityTypeConfiguration<SalesForecast>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SalesForecast> builder)
    {
        builder.ToTable("SalesForecast");
        builder.Property(x => x.Number).HasMaxLength(30);
        builder.Property(x => x.LaunchDate);
        builder.Property(x => x.CustomerId);
        builder.Property(x => x.ProjectName).HasMaxLength(200).IsRequired(false);
        builder.Property(x => x.SalesRegion).HasMaxLength(200);
        builder.Property(x => x.Salesperson).HasMaxLength(40);
        builder.Property(x => x.Status).HasMaxLength(50);

        builder.HasMany(x => x.SalesForecastItems)
            .WithOne()
            .HasForeignKey(x => x.SalesForecastId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.LaunchDate).HasDatabaseName("IX_SalesForecast_LaunchDate");
        builder.HasIndex(x => x.Status).HasDatabaseName("IX_SalesForecast_Status");

        builder.Navigation(x => x.SalesForecastItems).AutoInclude();
    }
}
