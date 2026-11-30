using Snow.Application.Dtos;

namespace MXERP.Application.Processes.Queries;

/// <summary>
/// 工序响应: 与 Java 侧 ProcessResponse 字段一致
/// <para>继承 <see cref="AuditedEntityDto"/>: 主键与创建/更新审计字段由基类提供。</para>
/// </summary>
public sealed class ProcessDto : AuditedEntityDto
{
    /// <summary>
    /// 工序类型
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// 工序代码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 工序名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 价格
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// 成本
    /// </summary>
    public decimal Cost { get; set; }

    /// <summary>
    /// 车房可用
    /// </summary>
    public bool IsCFUsable { get; set; }

    /// <summary>
    /// 库存可用
    /// </summary>
    public bool IsKCUsable { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }
}
