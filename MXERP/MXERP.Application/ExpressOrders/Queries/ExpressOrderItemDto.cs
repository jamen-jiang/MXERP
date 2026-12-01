namespace MXERP.Application.ExpressOrders.Queries;

/// <summary>
/// 快递单项响应
/// </summary>
public sealed class ExpressOrderItemDto
{
    /// <summary>
    /// 快递单项Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 快递单Id
    /// </summary>
    public long? ExpressOrderId { get; set; }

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
