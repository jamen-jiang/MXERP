using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.Apps;

namespace MXERP.Infrastructure.EFCore.Configurations;

/// <summary>
/// App表映射(对应 Java 的 @Table/@Column/@Index, 含内嵌 MetaVO)
/// </summary>
public sealed class AppConfiguration : IEntityTypeConfiguration<App>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<App> builder)
    {
        builder.ToTable("App");

        builder.Property(x => x.Type).HasMaxLength(50);
        builder.Property(x => x.ParentId).IsRequired(false);
        builder.Property(x => x.Level).IsRequired(false);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired(false);
        builder.Property(x => x.Path).HasMaxLength(500).IsRequired(false);
        builder.Property(x => x.Component).HasMaxLength(500).IsRequired(false);
        builder.Property(x => x.Redirect).HasMaxLength(500).IsRequired(false);
        builder.Property(x => x.License).HasMaxLength(200).IsRequired(false);
        builder.Property(x => x.Remark).HasMaxLength(500).IsRequired(false);

        builder.HasIndex(x => x.Name).HasDatabaseName("IX_App_Name");
        builder.HasIndex(x => x.Type).HasDatabaseName("IX_App_Type");

        builder.OwnsOne(x => x.Meta, meta =>
        {
            meta.Property(m => m.Title).HasColumnName("Title").HasMaxLength(200);
            meta.Property(m => m.I18nKey).HasColumnName("I18nKey").HasMaxLength(200).IsRequired(false);
            meta.Property(m => m.Icon).HasColumnName("Icon").HasMaxLength(500).IsRequired(false);
            meta.Property(m => m.IsKeepAlive).HasColumnName("IsKeepAlive");
            meta.Property(m => m.FixedIndexInTab).HasColumnName("FixedIndexInTab").IsRequired(false);
            meta.Property(m => m.IsMultiTab).HasColumnName("IsMultiTab");
            meta.Property(m => m.IsHide).HasColumnName("IsHide");
            meta.Property(m => m.Sort).HasColumnName("Sort").IsRequired(false);
        });
    }
}
