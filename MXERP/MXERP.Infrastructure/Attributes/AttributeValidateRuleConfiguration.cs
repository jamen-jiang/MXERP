using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.Attributes;

namespace MXERP.Infrastructure.Attributes;

/// <summary>
/// AttributeValidateRule表映射
/// </summary>
public sealed class AttributeValidateRuleConfiguration
    : IEntityTypeConfiguration<AttributeValidateRule>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<AttributeValidateRule> builder)
    {
        builder.ToTable("AttributeValidateRule");

        builder.Property(x => x.AttributeId);
        builder.Property(x => x.Expression).HasMaxLength(500);
        builder.Property(x => x.ErrorMessage).HasMaxLength(200);
        builder.Property(x => x.Sort).IsRequired(false);

        builder
            .HasIndex(x => x.AttributeId)
            .HasDatabaseName("IX_AttributeValidateRule_AttributeId");
        builder.HasIndex(x => x.Sort).HasDatabaseName("IX_AttributeValidateRule_Sort");
    }
}
