using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.SpecAttributes;
using SpecAttributeEntity = MXERP.Domain.SpecAttributes.SpecAttribute;

namespace MXERP.Infrastructure.SpecAttributes;

/// <summary>
/// SpecAttribute表映射
/// </summary>
public sealed class SpecAttributeConfiguration : IEntityTypeConfiguration<SpecAttributeEntity>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SpecAttributeEntity> builder)
    {
        builder.ToTable("SpecAttribute");

        builder.Property(x => x.ProductType).HasMaxLength(50);
        builder.Property(x => x.Code).HasMaxLength(50);
        builder.Property(x => x.Name).HasMaxLength(100);
        builder.Property(x => x.InputType).HasMaxLength(50);
        builder.Property(x => x.DataType).HasMaxLength(50);
        builder.Property(x => x.Sort).IsRequired(false);
        builder.Property(x => x.Remark).HasMaxLength(500).IsRequired(false);

        builder.HasIndex(x => x.ProductType).HasDatabaseName("IX_SpecAttribute_ProductType");
        builder.HasIndex(x => x.Code).HasDatabaseName("IX_SpecAttribute_Code");
        builder.HasIndex(x => x.Name).HasDatabaseName("IX_SpecAttribute_Name");
        builder.HasIndex(x => x.Sort).HasDatabaseName("IX_SpecAttribute_Sort");
        builder.HasIndex(x => new { x.ProductType, x.Code }).IsUnique().HasDatabaseName("UX_SpecAttribute_ProductType_Code").HasFilter("[IsDeleted] = 0");

        builder.HasMany(x => x.SpecAttributeItems)
            .WithOne()
            .HasForeignKey(x => x.SpecAttributeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.SpecAttributeValidateRules)
            .WithOne()
            .HasForeignKey(x => x.SpecAttributeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.SpecAttributeItems).AutoInclude();
        builder.Navigation(x => x.SpecAttributeValidateRules).AutoInclude();
    }
}
