namespace MXERP.Application.SalesSpus.Commands;

/// <summary>
/// 销售产品分配项载荷(对应 Java SalesSpuAssignItemPayload)
/// </summary>
public sealed class SalesSpuAssignItemPayload
{
    /// <summary>
    /// 序列
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// 产品Id
    /// </summary>
    public long? SpuId { get; set; }

    /// <summary>
    /// 仓库Id
    /// </summary>
    public long? WarehouseId { get; set; }

    /// <summary>
    /// 是否优先订购
    /// </summary>
    public bool? IsPriorityCustomized { get; set; }
}
