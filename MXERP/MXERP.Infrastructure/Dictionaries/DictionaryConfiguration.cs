using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.Dictionaries;

namespace MXERP.Infrastructure.Dictionaries;

/// <summary>
/// 字典实体配置
/// </summary>
public sealed class DictionaryConfiguration : IEntityTypeConfiguration<Dictionary>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Dictionary> builder)
    {
        builder.ToTable("Dictionary");
        builder.Property(x => x.Category).HasMaxLength(50);
        builder.Property(x => x.Name).HasMaxLength(50);
        builder.Property(x => x.Remark).HasMaxLength(500).IsRequired(false);
        builder.HasIndex(x => x.Name).HasDatabaseName("IX_Dictionary_Name");
        builder.HasMany(x => x.DictionaryItems).WithOne().HasForeignKey(i => i.DictionaryId).OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.DictionaryItems).AutoInclude();
    }
}
