namespace MXERP.Application.Common.Commands;

/// <summary>
/// 唯一 SKU 信息载荷: 对应 Java 侧 UniqueSkuInfoPayload
/// </summary>
public sealed class UniqueSkuInfoPayload
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">唯一标识</param>
    /// <param name="skuId">产品SkuId</param>
    /// <param name="warehouseId">仓库Id</param>
    /// <param name="qty">数量(可空, null 视为 0)</param>
    public UniqueSkuInfoPayload(long id, long skuId, long warehouseId, double? qty)
    {
        Id = id;
        SkuId = skuId;
        WarehouseId = warehouseId;
        Qty = qty ?? 0;
    }

    /// <summary>
    /// 唯一标识
    /// </summary>
    public long Id { get; }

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
}
