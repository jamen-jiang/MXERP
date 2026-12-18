using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.SalesSkus;

using MXERP.Infrastructure.EFCore.Configurations;

namespace MXERP.Infrastructure.SalesSkus;

/// <summary>
/// SalesSku表映射
/// </summary>
public sealed class SalesSkuConfiguration : IEntityTypeConfiguration<SalesSku>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SalesSku> builder)
    {
        builder.ToTable("SalesSku");

        builder.Property(x => x.ProductType).HasMaxLength(50);
        builder.Property(x => x.CustomerGroupId);
        builder.Property(x => x.SalesSpuId);
        builder.Property(x => x.AttributesSignature).HasMaxLength(500);
        builder.Property(x => x.Opc).HasMaxLength(100).IsRequired(false);
        builder.Property(x => x.SpecAttributes).HasSpecAttributeVOJsonConversion().HasColumnName("SpecAttributes").HasMaxLength(500).IsRequired(false);
        builder.Property(x => x.OtherAttributes).HasSortedDictionaryJsonConversion().HasColumnName("OtherAttributes").IsRequired(false);

        builder.HasIndex(x => x.ProductType).HasDatabaseName("IX_SalesSku_ProductType");
        builder.HasIndex(x => x.CustomerGroupId).HasDatabaseName("IX_SalesSku_CustomerGroupId");
        builder.HasIndex(x => x.SalesSpuId).HasDatabaseName("IX_SalesSku_SalesSpuId");
        builder.HasIndex(x => x.Opc).HasDatabaseName("IX_SalesSku_Opc");
        builder.HasIndex(x => x.AttributesSignature).IsUnique().HasDatabaseName("UX_SalesSku_AttributesSignature").HasFilter("[IsDeleted] = 0");
        builder.HasIndex(x => new { x.CustomerGroupId, x.Opc }).IsUnique().HasDatabaseName("UX_SalesSku_CustomerGroupId_Opc").HasFilter("[IsDeleted] = 0 AND [Opc] IS NOT NULL AND [Opc] <> ''");
    }
}
