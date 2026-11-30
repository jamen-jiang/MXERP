using LeaveWarehouseOrderItemEntity = MXERP.Domain.LeaveWarehouseOrders.LeaveWarehouseOrderItem;
using LeaveWarehouseOrderEntity = MXERP.Domain.LeaveWarehouseOrders.LeaveWarehouseOrder;
using LeaveStockBatchEntity = MXERP.Domain.LeaveStockBatches.LeaveStockBatch;
using CompanyEntity = MXERP.Domain.Companies.Company;
using SalesSpuEntity = MXERP.Domain.SalesSpus.SalesSpu;
using SpuEntity = MXERP.Domain.Spus.Spu;
using CurrencyEntity = MXERP.Domain.Currencies.Currency;

namespace MXERP.Application.LeaveWarehouseOrders.Queries;

/// <summary>
/// 出仓单项视图查询连接投影: 出仓单项 + 出仓单 + 出库批次 + 公司/发货公司/收货公司 + 销售产品 + 产品 + 币种
/// </summary>
/// <remarks>
/// 对齐 Java 侧 LeaveWarehouseOrderItemViewQueryMapper.xml 的 From 段。
/// </remarks>
public sealed class LeaveWarehouseOrderItemViewJoinShape
{
    /// <summary>
    /// 出仓单项
    /// </summary>
    public LeaveWarehouseOrderItemEntity Item { get; set; } = null!;

    /// <summary>
    /// 出仓单(可空)
    /// </summary>
    public LeaveWarehouseOrderEntity? Order { get; set; }

    /// <summary>
    /// 出库批次(可空)
    /// </summary>
    public LeaveStockBatchEntity? LeaveStockBatch { get; set; }

    /// <summary>
    /// 公司(可空)
    /// </summary>
    public CompanyEntity? Company { get; set; }

    /// <summary>
    /// 发货公司(可空)
    /// </summary>
    public CompanyEntity? SendCompany { get; set; }

    /// <summary>
    /// 收货公司(可空)
    /// </summary>
    public CompanyEntity? DeliveryCompany { get; set; }

    /// <summary>
    /// 销售产品(可空)
    /// </summary>
    public SalesSpuEntity? SalesSpu { get; set; }

    /// <summary>
    /// 产品(可空)
    /// </summary>
    public SpuEntity? Spu { get; set; }

    /// <summary>
    /// 币种(可空)
    /// </summary>
    public CurrencyEntity? Currency { get; set; }
}
