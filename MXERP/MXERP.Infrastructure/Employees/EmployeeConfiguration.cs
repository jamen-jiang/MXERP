using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.Employees;

namespace MXERP.Infrastructure.EFCore.Configurations;

/// <summary>
/// Employee表映射(对应 Java 的 @Table/@Column/@Index)
/// </summary>
public sealed class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("Employee");

        builder.Property(x => x.Name).HasMaxLength(50);
        builder.Property(x => x.Number).HasMaxLength(50);
        builder.Property(x => x.BarCode).HasMaxLength(50);
        builder.Property(x => x.Gender);
        builder.Property(x => x.IsEnable);
        builder.Property(x => x.DepartmentId);
        builder.Property(x => x.Remark).HasMaxLength(500).IsRequired(false);

        builder.HasIndex(x => x.Name).HasDatabaseName("IX_Employee_Name");
        builder.HasIndex(x => x.BarCode).HasDatabaseName("IX_Employee_BarCode");
        builder.HasIndex(x => x.DepartmentId).HasDatabaseName("IX_Employee_DepartmentId");
    }
}
