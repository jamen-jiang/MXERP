using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.Spus;

using MXERP.Infrastructure.EFCore.Configurations;

namespace MXERP.Infrastructure.Spus;

/// <summary>
/// Spu表映射
/// </summary>
public sealed class SpuConfiguration : IEntityTypeConfiguration<Spu>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Spu> builder)
    {
        builder.ToTable("Spu");

        builder.Property(x => x.ProductType).HasMaxLength(50);
        builder.Property(x => x.Group).HasColumnName("Group").HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.SupplierId);
        builder.Property(x => x.BrandId).IsRequired(false);
        builder.Property(x => x.Code).HasMaxLength(100);
        builder.Property(x => x.Name).HasMaxLength(200);
        builder.Property(x => x.Description).HasMaxLength(200).IsRequired(false);
        builder.Property(x => x.PurchasePrice).HasPrecision(18, 2);
        builder.Property(x => x.CurrencyId);
        builder.Property(x => x.UnitId);
        builder.Property(x => x.TaxRateId).IsRequired(false);
        builder.Property(x => x.Moq).HasPrecision(18, 2).IsRequired(false);
        builder.Property(x => x.IsDisabled);
        builder.Property(x => x.Remark).HasMaxLength(500).IsRequired(false);
        builder.Property(x => x.Attributes).HasSortedDictionaryJsonConversion().HasColumnName("Attributes").IsRequired(false);

        builder.HasIndex(x => x.ProductType).HasDatabaseName("IX_Spu_ProductType");
        builder.HasIndex(x => x.Group).HasDatabaseName("IX_Spu_Group");
        builder.HasIndex(x => x.SupplierId).HasDatabaseName("IX_Spu_SupplierId");
        builder.HasIndex(x => x.Code).HasDatabaseName("IX_Spu_Code");
        builder.HasIndex(x => x.Name).HasDatabaseName("IX_Spu_Name");
        builder.HasIndex(x => x.Code).IsUnique().HasDatabaseName("UX_Spu_Code").HasFilter("[IsDeleted] = 0");
    }
}
