using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.Jobs;

namespace MXERP.Infrastructure.Jobs;

/// <summary>
/// 任务表映射(对应 Java 的 @Table/@Column/@Index)
/// </summary>
public sealed class JobConfiguration : IEntityTypeConfiguration<Job>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Job> builder)
    {
        builder.ToTable("Job");
        builder.Property(x => x.Name).HasMaxLength(100);
        builder.Property(x => x.BeanName).HasMaxLength(100);
        builder.Property(x => x.MethodName).HasMaxLength(100);
        builder.Property(x => x.JobId).HasMaxLength(32).IsRequired(false);
        builder.Property(x => x.Cron).HasMaxLength(100);
        builder.Property(x => x.Remark).HasMaxLength(500).IsRequired(false);

        builder.HasIndex(x => x.Name).HasDatabaseName("IX_Job_Name");
    }
}
