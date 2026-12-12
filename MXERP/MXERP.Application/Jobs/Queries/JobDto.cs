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
    /// Hangfire 周期任务标识；停用时为 null
    /// </summary>
    public string? JobId { get; set; }

    /// <summary>
    /// Cron 表达式
    /// </summary>
    public string Cron { get; set; } = string.Empty;

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 下次执行时间: 未启用或表达式无效时为 null(对应 Java JobResponse.getNextTime)
    /// </summary>
    public DateTime? NextTime { get; set; }
}
