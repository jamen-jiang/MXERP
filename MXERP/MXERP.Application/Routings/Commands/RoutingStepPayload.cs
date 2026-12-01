namespace MXERP.Application.Routings.Commands;

/// <summary>
/// 路线工序行入参
/// </summary>
public sealed class RoutingStepPayload
{
    /// <summary>
    /// 工序Id
    /// </summary>
    public long WorkStepId { get; set; }

    /// <summary>
    /// 路线内顺序(相同值表示并行工序)
    /// </summary>
    public int Sequence { get; set; }

    /// <summary>
    /// 是否必须(缺省为 false)
    /// </summary>
    public bool IsMust { get; set; }

    /// <summary>
    /// 工时定额(可空)
    /// </summary>
    public int? TimeInMins { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }
}
