using BulkOrderItemEntity = MXERP.Domain.BulkOrderItems.BulkOrderItem;
using BulkOrderItemSalesSkuEntity = MXERP.Domain.BulkOrderItems.BulkOrderItemSalesSku;
using SalesSpuEntity = MXERP.Domain.SalesSpus.SalesSpu;

namespace MXERP.Infrastructure.BulkOrderItems;

/// <summary>
/// 批量订单项销售Sku查询载体: 销售Sku行 + 批量订单项 + 销售产品
/// </summary>
public sealed class BulkOrderItemSalesSkuShape
{
    /// <summary>
    /// 批量订单项销售Sku行
    /// </summary>
    public BulkOrderItemSalesSkuEntity SalesSku { get; set; } = null!;
    /// <summary>
    /// 批量订单项(可空)
    /// </summary>
    public BulkOrderItemEntity? BulkOrderItem { get; set; }
    /// <summary>
    /// 销售产品(可空)
    /// </summary>
    public SalesSpuEntity? SalesSpu { get; set; }
}
