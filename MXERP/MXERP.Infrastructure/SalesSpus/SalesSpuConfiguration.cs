using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.SalesSpus;

using MXERP.Infrastructure.EFCore.Configurations;

namespace MXERP.Infrastructure.SalesSpus;

/// <summary>
/// SalesSpu表映射
/// </summary>
public sealed class SalesSpuConfiguration : IEntityTypeConfiguration<SalesSpu>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SalesSpu> builder)
    {
        builder.ToTable("SalesSpu");

        builder.Property(x => x.ProductType).HasMaxLength(50);
        builder.Property(x => x.CustomerGroupId);
        builder.Property(x => x.Code).HasMaxLength(100);
        builder.Property(x => x.Name).HasMaxLength(200);
        builder.Property(x => x.Description).HasMaxLength(200).IsRequired(false);
        builder.Property(x => x.Price).HasPrecision(18, 2);
        builder.Property(x => x.BulkOrderPacketInfo).HasMaxLength(500).IsRequired(false);
        builder.Property(x => x.RetailOrderPacketInfo).HasMaxLength(500).IsRequired(false);
        builder.Property(x => x.Attributes).HasSortedDictionaryJsonConversion().HasColumnName("Attributes").IsRequired(false);

        builder.HasIndex(x => x.ProductType).HasDatabaseName("IX_SalesSpu_ProductType");
        builder.HasIndex(x => x.CustomerGroupId).HasDatabaseName("IX_SalesSpu_CustomerGroupId");
        builder.HasIndex(x => x.Code).HasDatabaseName("IX_SalesSpu_Code");
        builder.HasIndex(x => x.Name).HasDatabaseName("IX_SalesSpu_Name");
        builder.HasIndex(x => new { x.ProductType, x.CustomerGroupId, x.Code }).IsUnique().HasDatabaseName("UX_SalesSpu_ProductType_CustomerGroupId_Code").HasFilter("[IsDeleted] = 0");

        builder.HasMany(x => x.SalesSpuAssignItems).WithOne().HasForeignKey(x => x.SalesSpuId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(x => x.SalesSpuWorkSteps).WithOne().HasForeignKey(x => x.SalesSpuId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(x => x.SalesSpuRoutings).WithOne().HasForeignKey(x => x.SalesSpuId).OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.SalesSpuAssignItems).AutoInclude();
        builder.Navigation(x => x.SalesSpuWorkSteps).AutoInclude();
        builder.Navigation(x => x.SalesSpuRoutings).AutoInclude();
    }
}
