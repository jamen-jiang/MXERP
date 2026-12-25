using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.SpecAttributes;

namespace MXERP.Infrastructure.SpecAttributes;

/// <summary>
/// SpecAttributeValidateRule表映射
/// </summary>
public sealed class SpecAttributeValidateRuleConfiguration
    : IEntityTypeConfiguration<SpecAttributeValidateRule>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SpecAttributeValidateRule> builder)
    {
        builder.ToTable("SpecAttributeValidateRule");

        builder.Property(x => x.SpecAttributeId);
        builder.Property(x => x.Expression).HasMaxLength(500);
        builder.Property(x => x.ErrorMessage).HasMaxLength(200);
        builder.Property(x => x.Sort).IsRequired(false);

        builder
            .HasIndex(x => x.SpecAttributeId)
            .HasDatabaseName("IX_SpecAttributeValidateRule_SpecAttributeId");
        builder.HasIndex(x => x.Sort).HasDatabaseName("IX_SpecAttributeValidateRule_Sort");
    }
}
