using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.ExternalLeaveStockOrders;

namespace MXERP.Infrastructure.ExternalLeaveStockOrders;

/// <summary>
/// 外部出库单配置
/// </summary>
public sealed class ExternalLeaveStockOrderConfiguration : IEntityTypeConfiguration<ExternalLeaveStockOrder>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ExternalLeaveStockOrder> builder)
    {
        builder.ToTable("ExternalLeaveStockOrder");

        builder.Property(x => x.Number);
        builder.Property(x => x.ProductType).HasMaxLength(50);
        builder.Property(x => x.StoreId);
        builder.Property(x => x.CustomerGroupId);
        builder.Property(x => x.CustomerOrderNumber).HasMaxLength(100);
        builder.Property(x => x.CustomerPONumber).HasMaxLength(100).IsRequired(false);
        builder.Property(x => x.SalesSpuId);
        builder.Property(x => x.SalesSpuCode).HasMaxLength(100);
        builder.Property(x => x.SpuId);
        builder.Property(x => x.OrderQty);
        builder.Property(x => x.Qty);
        builder.Property(x => x.Status).HasMaxLength(50);
        builder.Property(x => x.OrderOn);
        builder.Property(x => x.DeliveryOn).IsRequired(false);
        builder.Property(x => x.SongCangKu);
        builder.Property(x => x.FaLiao);
        builder.Property(x => x.KouZhang);
        builder.Property(x => x.SongBaoZhuang);
        builder.Property(x => x.Etc).HasColumnName("ETC");
        builder.Property(x => x.DaMai);
        builder.Property(x => x.HuangYou);
        builder.Property(x => x.DaYinTiaoMa);
        builder.Property(x => x.HuanJingDai);
        builder.Property(x => x.TieBeiTie);
        builder.Property(x => x.DaBao);
        builder.Property(x => x.ZhuangXiangMingXi);
        builder.Property(x => x.ChuHuoJianCha);
        builder.Property(x => x.FengXiang);
        builder.Property(x => x.Remark).HasMaxLength(500).IsRequired(false);
        builder.Property(x => x.IsPrinted);
        builder.Property(x => x.PrinterId).IsRequired(false);
        builder.Property(x => x.Printer).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.PrintedTime).IsRequired(false);
        builder.Property(x => x.FinisherId).IsRequired(false);
        builder.Property(x => x.Finisher).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.FinishedTime).IsRequired(false);
        builder.Property(x => x.CancelerId).IsRequired(false);
        builder.Property(x => x.Canceler).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.CanceledTime).IsRequired(false);

        builder.HasMany(x => x.ExternalLeaveStockOrderTrackings)
            .WithOne()
            .HasForeignKey(x => x.ExternalLeaveStockOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.StoreId).HasDatabaseName("IX_ExternalLeaveStockOrder_StoreId");
        builder.HasIndex(x => x.CustomerGroupId).HasDatabaseName("IX_ExternalLeaveStockOrder_CustomerGroupId");
        builder.HasIndex(x => x.CustomerOrderNumber).HasDatabaseName("IX_ExternalLeaveStockOrder_CustomerOrderNumber");
        builder.HasIndex(x => x.CustomerPONumber).HasDatabaseName("IX_ExternalLeaveStockOrder_CustomerPONumber");
        builder.HasIndex(x => x.SalesSpuId).HasDatabaseName("IX_ExternalLeaveStockOrder_SalesSpuId");
        builder.HasIndex(x => x.SalesSpuCode).HasDatabaseName("IX_ExternalLeaveStockOrder_SalesSpuCode");
        builder.HasIndex(x => x.SpuId).HasDatabaseName("IX_ExternalLeaveStockOrder_SpuId");
        builder.HasIndex(x => x.Status).HasDatabaseName("IX_ExternalLeaveStockOrder_Status");

        builder.Navigation(x => x.ExternalLeaveStockOrderTrackings).AutoInclude();
    }
}
