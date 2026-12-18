using Snow.Application.Dtos;

namespace MXERP.Application.CustomerGroups.Queries;

/// <summary>
/// 客户分组响应
/// </summary>
public sealed class CustomerGroupDto : AuditedEntityDto
{
    /// <summary>
    /// 客户分组代码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 客户分组名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }
}
