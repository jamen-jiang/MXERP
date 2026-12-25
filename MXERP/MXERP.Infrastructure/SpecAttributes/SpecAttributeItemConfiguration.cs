using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.SpecAttributes;

namespace MXERP.Infrastructure.SpecAttributes;

/// <summary>
/// SpecAttributeItem表映射
/// </summary>
public sealed class SpecAttributeItemConfiguration : IEntityTypeConfiguration<SpecAttributeItem>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SpecAttributeItem> builder)
    {
        builder.ToTable("SpecAttributeItem");

        builder.Property(x => x.SpecAttributeId);
        builder.Property(x => x.Value).HasMaxLength(50);
        builder.Property(x => x.Name).HasMaxLength(100);
        builder.Property(x => x.IsDefault);
        builder.Property(x => x.Sort).IsRequired(false);

        builder.HasIndex(x => x.SpecAttributeId).HasDatabaseName("IX_SpecAttributeItem_SpecAttributeId");
        builder.HasIndex(x => x.Value).HasDatabaseName("IX_SpecAttributeItem_Value");
        builder.HasIndex(x => x.Sort).HasDatabaseName("IX_SpecAttributeItem_Sort");
        builder
            .HasIndex(x => new { x.SpecAttributeId, x.Value })
            .IsUnique()
            .HasDatabaseName("UX_SpecAttributeItem_SpecAttributeId_Value")
            .HasFilter("[IsDeleted] = 0");
    }
}
