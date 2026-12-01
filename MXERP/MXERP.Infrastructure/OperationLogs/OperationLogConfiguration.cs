using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.OperationLogs;

namespace MXERP.Infrastructure.EFCore.Configurations;

/// <summary>
/// OperationLog表映射(对应 Java 的 @Table/@Column/@Index)
/// </summary>
public sealed class OperationLogConfiguration : IEntityTypeConfiguration<OperationLog>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<OperationLog> builder)
    {
        builder.ToTable("OperationLog");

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
        builder.Property(x => x.TraceId).HasMaxLength(50);
        builder.Property(x => x.ApiModule).HasMaxLength(50);
        builder.Property(x => x.ApiName).HasMaxLength(50);
        builder.Property(x => x.ApiUrl).HasMaxLength(500);
        builder.Property(x => x.ApiMethod).HasMaxLength(50);
        builder.Property(x => x.Ip).HasMaxLength(200).HasColumnName("IP").IsRequired(false);
        builder.Property(x => x.City).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.UserAgent).HasMaxLength(500).IsRequired(false);
        builder.Property(x => x.Browser).HasMaxLength(200).IsRequired(false);
        builder.Property(x => x.Os).HasMaxLength(200).IsRequired(false);

        builder.HasIndex(x => x.TraceId).HasDatabaseName("IX_OperationLog_TraceId");
        builder.HasIndex(x => x.ApiModule).HasDatabaseName("IX_OperationLog_ApiModule");
        builder.HasIndex(x => x.ApiName).HasDatabaseName("IX_OperationLog_ApiName");
        builder.HasIndex(x => x.ApiUrl).HasDatabaseName("IX_OperationLog_ApiUrl");
    }
}
