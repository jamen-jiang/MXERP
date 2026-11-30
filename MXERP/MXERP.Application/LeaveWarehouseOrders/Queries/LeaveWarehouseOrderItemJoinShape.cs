using LeaveWarehouseOrderItemEntity = MXERP.Domain.LeaveWarehouseOrders.LeaveWarehouseOrderItem;
using LeaveStockBatchEntity = MXERP.Domain.LeaveStockBatches.LeaveStockBatch;
using SpuEntity = MXERP.Domain.Spus.Spu;
using SalesSpuEntity = MXERP.Domain.SalesSpus.SalesSpu;
using CurrencyEntity = MXERP.Domain.Currencies.Currency;

namespace MXERP.Application.LeaveWarehouseOrders.Queries;

/// <summary>
/// 出仓单项查询连接投影: 出仓单项 + 出库批次 + 产品 + 销售产品 + 币种
/// </summary>
public sealed class LeaveWarehouseOrderItemJoinShape
{
    /// <summary>
    /// 出仓单项
    /// </summary>
    public LeaveWarehouseOrderItemEntity Item { get; set; } = null!;

    /// <summary>
    /// 出库批次(可空)
    /// </summary>
    public LeaveStockBatchEntity? LeaveStockBatch { get; set; }

    /// <summary>
    /// 产品(可空)
    /// </summary>
    public SpuEntity? Spu { get; set; }

    /// <summary>
    /// 销售产品(可空)
    /// </summary>
    public SalesSpuEntity? SalesSpu { get; set; }

    /// <summary>
    /// 币种(可空)
    /// </summary>
    public CurrencyEntity? Currency { get; set; }
}
