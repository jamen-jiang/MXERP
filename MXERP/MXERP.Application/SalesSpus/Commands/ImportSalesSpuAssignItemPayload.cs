namespace MXERP.Application.SalesSpus.Commands;

/// <summary>
/// 导入销售产品分配项载荷(对应 Java ImportSalesSpuAssignItemPayload)
/// </summary>
public sealed class ImportSalesSpuAssignItemPayload
{
    /// <summary>
    /// 序列
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// 产品代码
    /// </summary>
    public string SpuCode { get; set; } = string.Empty;

    /// <summary>
    /// 仓库代码
    /// </summary>
    public string WarehouseCode { get; set; } = string.Empty;

    /// <summary>
    /// 是否优先订购
    /// </summary>
    public bool? IsPriorityCustomized { get; set; }
}
