using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.SemiProductRequisitions;
using MXERP.Infrastructure.EFCore.Configurations;

namespace MXERP.Infrastructure.SemiProductRequisitions;

/// <summary>
/// 半成品备货申请明细规格行实体配置
/// </summary>
public sealed class SemiProductRequisitionItemSkuConfiguration : IEntityTypeConfiguration<SemiProductRequisitionItemSku>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SemiProductRequisitionItemSku> builder)
    {
        builder.ToTable("SemiProductRequisitionItemSku");
        builder.Property(x => x.SemiProductRequisitionItemId);
        builder.Property(x => x.SpuCode).HasMaxLength(100);
        builder.Property(x => x.SpuDescription).HasMaxLength(500);
        builder.Property(x => x.SupplierId);
        builder
            .Property(x => x.SpecAttributes)
            .HasSpecAttributeVOJsonConversion()
            .HasColumnName("SpecAttributes")
            .IsRequired(false);
        builder.Property(x => x.Qty);
        builder.Property(x => x.Price).HasPrecision(18, 2);

        builder.HasIndex(x => x.SemiProductRequisitionItemId).HasDatabaseName("IX_SemiProductRequisitionItemSku_SemiProductRequisitionItemId");
    }
}
