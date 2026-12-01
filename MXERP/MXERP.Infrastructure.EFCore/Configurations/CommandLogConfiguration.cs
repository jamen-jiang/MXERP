using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.CommandLogs;

namespace MXERP.Infrastructure.EFCore.Configurations;

/// <summary>
/// CommandLog表映射(对应 Java 的 @Table/@Column/@Index)
/// </summary>
public sealed class CommandLogConfiguration : IEntityTypeConfiguration<CommandLog>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<CommandLog> builder)
    {
        builder.ToTable("CommandLog");

        builder.Property(x => x.UserId).IsRequired(false);
        builder.Property(x => x.UserName).IsRequired(false);
        builder.Property(x => x.StartedTime);
        builder.Property(x => x.EndedTime);
        builder.Property(x => x.ElapsedMilliseconds);
        builder.Property(x => x.Request).IsRequired(false);
        builder.Property(x => x.Response).IsRequired(false);
        builder.Property(x => x.IsSuccess);
        builder.Property(x => x.ErrorMessage).IsRequired(false);
        builder.Property(x => x.Exception).IsRequired(false);
        builder.Property(x => x.TraceId).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.Name).HasMaxLength(200);
        builder.Property(x => x.TypeName).HasMaxLength(200);

        builder.HasIndex(x => x.TraceId).HasDatabaseName("IX_CommandLog_TraceId");
        builder.HasIndex(x => x.Name).HasDatabaseName("IX_CommandLog_Name");
        builder.HasIndex(x => x.TypeName).HasDatabaseName("IX_CommandLog_TypeName");
    }
}
