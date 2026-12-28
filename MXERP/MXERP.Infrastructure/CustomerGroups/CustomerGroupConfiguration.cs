using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.CustomerGroups;

namespace MXERP.Infrastructure.CustomerGroups;

/// <summary>
/// 客户分组表映射
/// </summary>
public sealed class CustomerGroupConfiguration : IEntityTypeConfiguration<CustomerGroup>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<CustomerGroup> builder)
    {
        builder.ToTable("CustomerGroup");

        builder.Property(x => x.Type).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.Code).HasMaxLength(50);
        builder.Property(x => x.Name).HasMaxLength(100);
        builder.Property(x => x.CurrencyId);
        builder.Property(x => x.PayMode).HasMaxLength(50);
        builder.Property(x => x.Address).HasMaxLength(800);
        builder.Property(x => x.Remark).HasMaxLength(500).IsRequired(false);

        builder.HasIndex(x => x.Name).HasDatabaseName("IX_CustomerGroup_Name");

        // Code 唯一, 但只约束未删除的行(过滤唯一索引 WHERE IsDeleted = 0)。
        builder.HasIndex(x => x.Code)
            .IsUnique()
            .HasDatabaseName("UX_CustomerGroup_Code")
            .HasFilter("[IsDeleted] = 0");
    }
}
