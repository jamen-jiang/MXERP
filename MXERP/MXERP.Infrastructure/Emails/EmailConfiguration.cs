using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.Emails;

namespace MXERP.Infrastructure.Emails;

/// <summary>
/// 邮件实体配置
/// </summary>
public sealed class EmailConfiguration : IEntityTypeConfiguration<Email>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Email> builder)
    {
        builder.ToTable("Email");
        builder.Property(x => x.From).HasMaxLength(200).HasColumnName("From");
        builder.Property(x => x.Name).HasMaxLength(200);
        builder.Property(x => x.To).HasMaxLength(2000).HasColumnName("To");
        builder.Property(x => x.Cc).HasMaxLength(2000).IsRequired(false);
        builder.Property(x => x.Subject).HasMaxLength(500);
        builder.Property(x => x.Content);
        builder.Property(x => x.IsSuccess);
        builder.Property(x => x.ErrorMessage).IsRequired(false);
        builder.Property(x => x.ExceptionText).HasColumnName("Exception").IsRequired(false);
        builder.Property(x => x.SendedTime).IsRequired(false);
        builder.HasIndex(x => x.From).HasDatabaseName("IX_Email_From");
        builder.HasIndex(x => x.Cc).HasDatabaseName("IX_Email_Cc");
        builder.HasIndex(x => x.Subject).HasDatabaseName("IX_Email_Subject");
        builder.HasIndex(x => x.To).HasDatabaseName("IX_Email_To");
        builder.HasIndex(x => x.Name).HasDatabaseName("IX_Email_Name");
        builder.HasIndex(x => x.IsSuccess).HasDatabaseName("IX_Email_IsSuccess");
        builder.HasIndex(x => x.SendedTime).IsDescending().HasDatabaseName("IX_Email_SendedOn");
        builder.HasMany(x => x.EmailAttachments).WithOne().HasForeignKey(a => a.EmailId).OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.EmailAttachments).AutoInclude();
    }
}
