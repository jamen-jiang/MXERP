using MXERP.Application.Departments.Queries;
using Snow.Application.Dtos;

namespace MXERP.Application.OrderEvents.Queries;

/// <summary>
/// 订单事件响应: 与 Java 侧 OrderEventResponse 字段一致
/// <para>departments / orderEventItems 是 Java 里 eager 拉取的嵌套集合, C# 侧在查询服务里批量回填。</para>
/// </summary>
public sealed class OrderEventDto : AuditedEntityDto
{
    /// <summary>
    /// 订单类型
    /// </summary>
    public string OrderType { get; set; } = string.Empty;

    /// <summary>
    /// 订单状态
    /// </summary>
    public string OrderStatus { get; set; } = string.Empty;

    /// <summary>
    /// 指定收件人
    /// </summary>
    public string? To { get; set; }

    /// <summary>
    /// 指定抄送人
    /// </summary>
    public string? Cc { get; set; }

    /// <summary>
    /// 邮件主题
    /// </summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// 邮件模板
    /// </summary>
    public string Template { get; set; } = string.Empty;

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 部门列表
    /// </summary>
    public List<DepartmentDto> Departments { get; set; } = [];

    /// <summary>
    /// 订单事件项列表
    /// </summary>
    public List<OrderEventItemDto> OrderEventItems { get; set; } = [];

    /// <summary>
    /// 部门Id列表: 对齐 Java 侧派生的 getDepartmentIds()
    /// </summary>
    public List<long> DepartmentIds => Departments.Select(x => x.Id).ToList();
}
