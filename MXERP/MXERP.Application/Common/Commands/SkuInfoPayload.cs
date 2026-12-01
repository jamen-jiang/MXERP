namespace MXERP.Application.Common.Commands;

/// <summary>
/// SKU 信息载荷: 对应 Java 侧 common/command/SkuInfoPayload
/// </summary>
public sealed class SkuInfoPayload
{
    /// <summary>
    /// 构造器
    /// </summary>
    public SkuInfoPayload()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="skuId">产品SkuId</param>
    /// <param name="warehouseId">仓库Id</param>
    /// <param name="qty">数量(可空, 为空视为0)</param>
    public SkuInfoPayload(long skuId, long warehouseId, double? qty)
    {
        SkuId = skuId;
        WarehouseId = warehouseId;
        Qty = qty ?? 0;
    }

    /// <summary>
    /// 产品SkuId
    /// </summary>
    public long SkuId { get; set; }

    /// <summary>
    /// 仓库Id
    /// </summary>
    public long WarehouseId { get; set; }

    /// <summary>
    /// 数量
    /// </summary>
    public double Qty { get; set; }
}
