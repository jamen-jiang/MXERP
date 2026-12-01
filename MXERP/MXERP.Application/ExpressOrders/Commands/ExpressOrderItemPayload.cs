namespace MXERP.Application.ExpressOrders.Commands;

/// <summary>
/// 快递单项载荷
/// </summary>
public sealed class ExpressOrderItemPayload
{
    /// <summary>
    /// 行号
    /// </summary>
    public int RowNumber { get; set; }

    /// <summary>
    /// 快递单号
    /// </summary>
    public string ExpressOrderNumber { get; set; } = string.Empty;

    /// <summary>
    /// 格口
    /// </summary>
    public string Grid { get; set; } = string.Empty;

    /// <summary>
    /// 订单号
    /// </summary>
    public string OrderNumber { get; set; } = string.Empty;

    /// <summary>
    /// 客户PO号
    /// </summary>
    public string CustomerPONumber { get; set; } = string.Empty;

    /// <summary>
    /// 镜种名称
    /// </summary>
    public string LensName { get; set; } = string.Empty;

    /// <summary>
    /// 数量
    /// </summary>
    public int Qty { get; set; }
}
