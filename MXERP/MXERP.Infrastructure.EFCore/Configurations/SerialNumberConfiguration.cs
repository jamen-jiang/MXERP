using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.SerialNumbers;

namespace MXERP.Infrastructure.EFCore.Configurations;

/// <summary>
/// SerialNumber表映射
/// </summary>
public sealed class SerialNumberConfiguration : IEntityTypeConfiguration<SerialNumber>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SerialNumber> builder)
    {
        builder.ToTable("SerialNumber");

        builder.Property(x => x.Type).HasMaxLength(50);
        builder.Property(x => x.Number);
        builder.Property(x => x.Prefix).HasMaxLength(20);
        builder.Property(x => x.Year);
        builder.Property(x => x.Month);
        builder.Property(x => x.Day);
        builder.Property(x => x.DateFormat).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.Pad);
        builder.Property(x => x.PadSymbol).HasMaxLength(1);
        builder.Property(x => x.IsSplit);
        builder.Property(x => x.SplitSymbol).HasMaxLength(1);
        builder.Property(x => x.Rule).HasMaxLength(50).IsRequired(false);

        builder.HasIndex(x => x.Number).HasDatabaseName("IX_SerialNumber_Number");
        builder.HasIndex(x => x.Type).IsUnique().HasDatabaseName("UX_SerialNumber_Type").HasFilter("[IsDeleted] = 0");
    }
}
