using Snow.Application.Dtos;

namespace MXERP.Application.ExpressOrders.Queries;

/// <summary>
/// 快递单响应
/// </summary>
/// <remarks>
/// Java 侧 ExpressOrderResponse 的 expressOrderItems 只在 getById / getByNumber 时填充,
/// 分页查询不返回子项; 这里同样只在详情与按单号查询时填充。
/// </remarks>
public sealed class ExpressOrderDto : AuditedEntityDto
{
    /// <summary>
    /// 快递单号
    /// </summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>
    /// 客户代码
    /// </summary>
    public string CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 快递单项
    /// </summary>
    public List<ExpressOrderItemDto> ExpressOrderItems { get; set; } = [];
}
