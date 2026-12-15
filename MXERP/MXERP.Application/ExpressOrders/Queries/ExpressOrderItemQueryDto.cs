using Snow.Application.Dtos;

namespace MXERP.Application.ExpressOrders.Queries;

/// <summary>
/// 快递单项分页响应: 与 Java 侧 ExpressOrderItemQueryResponse 字段一致
/// <para>继承 <see cref="AuditedEntityDto"/>: 审计字段对应 CreatorId/Creator/CreationTime/LastModifierId/LastModifier/LastModificationTime。</para>
/// </summary>
public sealed class ExpressOrderItemQueryDto : AuditedEntityDto
{
    /// <summary>
    /// 快递单Id
    /// </summary>
    public long? ExpressOrderId { get; set; }

    /// <summary>
    /// 快递单号
    /// </summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>
    /// 客户代码
    /// </summary>
    public string CustomerCode { get; set; } = string.Empty;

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
