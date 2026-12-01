using Snow.Application.Dtos;

namespace MXERP.Application.Jobs.Queries;

/// <summary>
/// 定时任务(对应 Java JobResponse)
/// </summary>
public sealed class JobDto : AuditedEntityDto
{
    /// <summary>
    /// 名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Bean 名称
    /// </summary>
    public string BeanName { get; set; } = string.Empty;

    /// <summary>
    /// 方法名
    /// </summary>
    public string MethodName { get; set; } = string.Empty;

    /// <summary>
    /// Cron 表达式
    /// </summary>
    public string Cron { get; set; } = string.Empty;

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnable { get; set; }

    /// <summary>
    /// 下次执行时间: 未启用或表达式无效时为 null(对应 Java JobResponse.getNextTime)
    /// </summary>
    public DateTime? NextTime { get; set; }
}
