namespace MXERP.Application.PurchaseOrders.Commands;

/// <summary>
/// 采购单产品项载荷: 对应 Java 侧 PurchaseOrderItemPayload(extends SkuInfoPayload, 多单价/税率/打折)
/// </summary>
public sealed class PurchaseOrderItemPayload
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="skuId">产品SkuId</param>
    /// <param name="warehouseId">仓库Id</param>
    /// <param name="qty">数量(可空, null 视为 0)</param>
    /// <param name="price">单价(可空)</param>
    /// <param name="taxRate">税率(可空)</param>
    /// <param name="discount">打折(可空)</param>
    public PurchaseOrderItemPayload(long skuId, long warehouseId, double? qty, decimal? price, decimal? taxRate, double? discount)
    {
        SkuId = skuId;
        WarehouseId = warehouseId;
        Qty = qty ?? 0;
        Price = price;
        TaxRate = taxRate;
        Discount = discount;
    }

    /// <summary>
    /// 产品SkuId
    /// </summary>
    public long SkuId { get; }

    /// <summary>
    /// 仓库Id
    /// </summary>
    public long WarehouseId { get; }

    /// <summary>
    /// 数量
    /// </summary>
    public double Qty { get; }

    /// <summary>
    /// 单价(可空)
    /// </summary>
    public decimal? Price { get; }

    /// <summary>
    /// 税率(可空)
    /// </summary>
    public decimal? TaxRate { get; }

    /// <summary>
    /// 打折(可空)
    /// </summary>
    public double? Discount { get; }
}
