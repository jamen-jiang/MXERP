using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.EnterStockOrders;

namespace MXERP.Infrastructure.EnterStockOrders;

/// <summary>
/// 入库单关联配置
/// </summary>
public class EnterStockOrderRelationConfiguration
    : IEntityTypeConfiguration<EnterStockOrderRelation>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<EnterStockOrderRelation> builder)
    {
        builder.ToTable("EnterStockOrderRelation");

        builder.Property(x => x.EnterStockOrderItemId);
        builder.Property(x => x.RelationType).HasMaxLength(50);
        builder.Property(x => x.RelationId);
        builder.Property(x => x.RelationItemId);
        builder.Property(x => x.RelationNumber).HasMaxLength(30);
        builder.Property(x => x.Qty);

        builder
            .HasIndex(x => x.EnterStockOrderItemId)
            .HasDatabaseName("IX_EnterStockOrderRelation_EnterStockOrderItemId");
        builder
            .HasIndex(x => x.RelationId)
            .HasDatabaseName("IX_EnterStockOrderRelation_RelationId");
        builder
            .HasIndex(x => x.RelationItemId)
            .HasDatabaseName("IX_EnterStockOrderRelation_RelationItemId");
        builder
            .HasIndex(x => x.RelationNumber)
            .HasDatabaseName("IX_EnterStockOrderRelation_RelationNumber");
    }
}
