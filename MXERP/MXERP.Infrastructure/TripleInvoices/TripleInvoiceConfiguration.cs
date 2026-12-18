using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.TripleInvoices;

namespace MXERP.Infrastructure.TripleInvoices;

/// <summary>
/// 三联发票配置
/// </summary>
public sealed class TripleInvoiceConfiguration : IEntityTypeConfiguration<TripleInvoice>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<TripleInvoice> builder)
    {
        builder.ToTable("TripleInvoice");

        builder.Property(x => x.Number).HasMaxLength(30);
        builder.Property(x => x.CustomerInvoiceTitleNumber).HasMaxLength(30);
        builder.Property(x => x.RetailOrderId);
        builder.Property(x => x.RetailOrderNumber).HasMaxLength(30);
        builder.Property(x => x.RetailOrderCustomerOrderNumber).HasMaxLength(100);
        builder.Property(x => x.RetailOrderCustomerPONumber).HasMaxLength(100).IsRequired(false);
        builder.Property(x => x.StoreId);
        builder.Property(x => x.CustomerGroupId);
        builder.Property(x => x.StoreCode).HasMaxLength(50);
        builder.Property(x => x.StoreNumber).HasMaxLength(50);
        builder.Property(x => x.StoreInvoiceTitle).HasMaxLength(50);
        builder.Property(x => x.StoreAddress).HasMaxLength(800).IsRequired(false);
        builder.Property(x => x.StoreTelephone).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.SalesSpuIdR);
        builder.Property(x => x.SalesSpuCodeR).HasMaxLength(100);
        builder.Property(x => x.CustomerSpuIdR).IsRequired(false);
        builder.Property(x => x.CustomerSpuCodeR).HasMaxLength(100).IsRequired(false);
        builder.Property(x => x.SpuIdR);
        builder.Property(x => x.WarehouseIdR);
        builder.Property(x => x.DegreesTypeR).HasMaxLength(5);
        builder.Property(x => x.Sphr);
        builder.Property(x => x.Cylr);
        builder.Property(x => x.Addr).IsRequired(false);
        builder.Property(x => x.DiameterR).IsRequired(false);
        builder.Property(x => x.Axisr).IsRequired(false);
        builder.Property(x => x.Pdr).IsRequired(false);
        builder.Property(x => x.Phr).IsRequired(false);
        builder.Property(x => x.BaseR).HasMaxLength(5).IsRequired(false);
        builder.Property(x => x.CenterThicknessR).IsRequired(false);
        builder.Property(x => x.KnifeSideR).IsRequired(false);
        builder.Property(x => x.DecenterR).HasMaxLength(200).IsRequired(false);
        builder.Property(x => x.PrismR).HasMaxLength(200).IsRequired(false);
        builder.Property(x => x.QtyR);
        builder.Property(x => x.SalesSpuIdL);
        builder.Property(x => x.SalesSpuCodeL).HasMaxLength(100);
        builder.Property(x => x.CustomerSpuIdL).IsRequired(false);
        builder.Property(x => x.CustomerSpuCodeL).HasMaxLength(100).IsRequired(false);
        builder.Property(x => x.SpuIdL);
        builder.Property(x => x.WarehouseIdL);
        builder.Property(x => x.DegreesTypeL).HasMaxLength(5);
        builder.Property(x => x.Sphl);
        builder.Property(x => x.Cyll);
        builder.Property(x => x.Addl).IsRequired(false);
        builder.Property(x => x.DiameterL).IsRequired(false);
        builder.Property(x => x.Axisl).IsRequired(false);
        builder.Property(x => x.Pdl).IsRequired(false);
        builder.Property(x => x.Phl).IsRequired(false);
        builder.Property(x => x.BaseL).HasMaxLength(5).IsRequired(false);
        builder.Property(x => x.CenterThicknessL).IsRequired(false);
        builder.Property(x => x.KnifeSideL).IsRequired(false);
        builder.Property(x => x.DecenterL).HasMaxLength(200).IsRequired(false);
        builder.Property(x => x.PrismL).HasMaxLength(200).IsRequired(false);
        builder.Property(x => x.QtyL);
        builder.Property(x => x.Remark).HasMaxLength(500).IsRequired(false);

        builder.HasIndex(x => x.StoreId).HasDatabaseName("IX_TripleInvoice_StoreId");
        builder.HasIndex(x => x.CustomerGroupId).HasDatabaseName("IX_TripleInvoice_CustomerGroupId");
        builder.HasIndex(x => x.RetailOrderId).IsUnique().HasDatabaseName("UX_TripleInvoice_RetailOrderId").HasFilter("[IsDeleted] = 0");
        builder.HasIndex(x => x.RetailOrderNumber).IsUnique().HasDatabaseName("UX_TripleInvoice_RetailOrderNumber").HasFilter("[IsDeleted] = 0");
    }
}
