using MXERP.Domain.ExpressOrders;

namespace MXERP.Application.ExpressOrderItems.Queries;

/// <summary>
/// 快递单项查询的中间形状: 快递单项左连接快递单
/// <para>快递单只用于补快递单号/客户代码与审计字段, 单项没挂快递单时为空。</para>
/// </summary>
public sealed class ExpressOrderItemJoinShape
{
    /// <summary>
    /// 快递单项
    /// </summary>
    public ExpressOrderItem Item { get; set; } = null!;

    /// <summary>
    /// 快递单(可空)
    /// </summary>
    public ExpressOrder? Order { get; set; }
}
