namespace MXERP.Application.OrderEvents.Commands;

/// <summary>
/// 订单事件项载荷: 对应 Java 侧 OrderEventItemPayload
/// <para>新增/修改订单事件时逐项传入, 由处理器转换成领域层的 OrderEventItemData。</para>
/// </summary>
public sealed class OrderEventItemPayload
{
    /// <summary>
    /// 订单事件项Id(新增时为空, 修改时非空表示保留/更新已有项)
    /// </summary>
    public long? Id { get; set; }

    /// <summary>
    /// 指定收件人
    /// </summary>
    public string? To { get; set; }

    /// <summary>
    /// 指定抄送人
    /// </summary>
    public string? Cc { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 客户组Id列表
    /// </summary>
    public List<long>? CustomerGroupIds { get; set; }
}
