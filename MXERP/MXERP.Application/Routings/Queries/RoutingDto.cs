using Snow.Application.Dtos;

namespace MXERP.Application.Routings.Queries;

/// <summary>
/// 工艺路线响应
/// </summary>
public sealed class RoutingDto : AuditedEntityDto
{
    /// <summary>
    /// 路线代码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 路线名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 是否停用
    /// </summary>
    public bool Disabled { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 工序行列表
    /// </summary>
    public List<RoutingStepDto> RoutingSteps { get; set; } = [];

    /// <summary>
    /// 工序Id集合(计算属性, 对应 Java RoutingResponse.getWorkStepIds)
    /// </summary>
    public List<long> WorkStepIds
    {
        get { return [.. RoutingSteps.Select(x => x.WorkStepId)]; }
    }

    /// <summary>
    /// 工序数量(计算属性, 对应 Java RoutingResponse.getStepCount)
    /// </summary>
    public int StepCount
    {
        get { return RoutingSteps.Count; }
    }
}
