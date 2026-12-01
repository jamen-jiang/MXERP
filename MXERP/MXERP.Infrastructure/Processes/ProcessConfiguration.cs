using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.Processes;

namespace MXERP.Infrastructure.EFCore.Configurations;

/// <summary>
/// Process表映射
/// </summary>
public sealed class ProcessConfiguration : IEntityTypeConfiguration<Process>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Process> builder)
    {
        builder.ToTable("Process");

        builder.Property(x => x.Type).HasMaxLength(50);
        builder.Property(x => x.Code).HasMaxLength(100);
        builder.Property(x => x.Name).HasMaxLength(100);
        builder.Property(x => x.Price).HasPrecision(18, 2);
        builder.Property(x => x.Cost).HasPrecision(18, 2);
        builder.Property(x => x.IsCFUsable);
        builder.Property(x => x.IsKCUsable);
        builder.Property(x => x.Remark).HasMaxLength(500).IsRequired(false);

        builder.HasIndex(x => x.Type).HasDatabaseName("IX_Process_Type");
        builder.HasIndex(x => x.Code).HasDatabaseName("IX_Process_Code");
        builder.HasIndex(x => x.Name).HasDatabaseName("IX_Process_Name");
        builder.HasIndex(x => new { x.Type, x.Code }).IsUnique().HasDatabaseName("UX_Process_Type_Code").HasFilter("[IsDeleted] = 0");
    }
}
