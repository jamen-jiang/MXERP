using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.CustomerInvoiceTitleNumbers;

namespace MXERP.Infrastructure.CustomerInvoiceTitleNumbers;

/// <summary>
/// CustomerInvoiceTitleNumber表映射
/// </summary>
public sealed class CustomerInvoiceTitleNumberConfiguration : IEntityTypeConfiguration<CustomerInvoiceTitleNumber>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<CustomerInvoiceTitleNumber> builder)
    {
        builder.ToTable("CustomerInvoiceTitleNumber");

        builder.Property(x => x.InvoiceTitle).HasMaxLength(50);
        builder.Property(x => x.Number);
        builder.Property(x => x.Year);
        builder.Property(x => x.Month);
        builder.Property(x => x.Day);
        builder.Property(x => x.PadNumber);
        builder.Property(x => x.Rule).HasMaxLength(50).IsRequired(false);

        builder.HasIndex(x => x.Number).HasDatabaseName("IX_CustomerInvoiceTitleNumber_Number");
        builder.HasIndex(x => x.InvoiceTitle).IsUnique().HasDatabaseName("UX_CustomerInvoiceTitleNumber_InvoiceTitle").HasFilter("[IsDeleted] = 0");
    }
}
