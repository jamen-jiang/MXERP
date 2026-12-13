using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.Skus;

using MXERP.Infrastructure.EFCore.Configurations;

namespace MXERP.Infrastructure.Skus;

/// <summary>
/// Sku表映射
/// </summary>
public sealed class SkuConfiguration : IEntityTypeConfiguration<Sku>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Sku> builder)
    {
        builder.ToTable("Sku");

        builder.Property(x => x.ProductType).HasMaxLength(50);
        builder.Property(x => x.SpuId);
        builder.Property(x => x.AttributesSignature).HasMaxLength(500);
        builder.Property(x => x.Opc).HasMaxLength(100).IsRequired(false);
        builder.Property(x => x.PurchasePrice).HasPrecision(18, 2).IsRequired(false);
        builder.Property(x => x.CurrencyId).IsRequired(false);
        builder.Property(x => x.UnitId).IsRequired(false);
        builder.Property(x => x.TaxRateId).IsRequired(false);
        builder.Property(x => x.IsDisabled);
        builder.Property(x => x.Moq).HasPrecision(18, 2).IsRequired(false);
        builder.Property(x => x.SpecAttributes).HasSpecAttributeVOJsonConversion().HasColumnName("SpecAttributes").HasMaxLength(500).IsRequired(false);
        builder.Property(x => x.OtherAttributes).HasSortedDictionaryJsonConversion().HasColumnName("OtherAttributes").IsRequired(false);

        builder.HasIndex(x => x.ProductType).HasDatabaseName("IX_Sku_ProductType");
        builder.HasIndex(x => x.SpuId).HasDatabaseName("IX_Sku_SpuId");
        builder.HasIndex(x => x.Opc).HasDatabaseName("IX_Sku_Opc");
        builder.HasIndex(x => x.AttributesSignature).IsUnique().HasDatabaseName("UX_Sku_AttributesSignature").HasFilter("[IsDeleted] = 0");
        builder.HasIndex(x => new { x.SpuId, x.Opc }).IsUnique().HasDatabaseName("UX_Sku_SpuId_Opc").HasFilter("[IsDeleted] = 0 AND [Opc] IS NOT NULL AND [Opc] <> ''");
    }
}
