using Snow.Application.Dtos;

namespace MXERP.Application.Warehouses.Queries;

/// <summary>
/// 仓库响应: 与 Java 侧 WarehouseResponse 字段一致
/// <para>继承 <see cref="AuditedEntityDto"/>: 主键与创建/更新审计字段由基类提供。</para>
/// </summary>
public sealed class WarehouseDto : AuditedEntityDto
{
    /// <summary>
    /// 仓库代码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 仓库名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 仓库地址(可空)
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// 管理人(可空)
    /// </summary>
    public string? ManageManName { get; set; }

    /// <summary>
    /// 联系电话(可空)
    /// </summary>
    public string? Telephone { get; set; }

    /// <summary>
    /// 是否默认
    /// </summary>
    public bool IsDefault { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }
}
