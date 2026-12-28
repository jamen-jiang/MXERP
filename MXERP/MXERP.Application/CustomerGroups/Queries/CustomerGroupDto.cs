using Snow.Application.Dtos;

namespace MXERP.Application.CustomerGroups.Queries;

/// <summary>
/// 客户分组响应
/// </summary>
public sealed class CustomerGroupDto : AuditedEntityDto
{
    /// <summary>
    /// 类型
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// 客户分组代码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 客户分组名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 币种Id
    /// </summary>
    public long CurrencyId { get; set; }

    /// <summary>
    /// 币种代码
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 付款方式
    /// </summary>
    public string? PayMode { get; set; }

    /// <summary>
    /// 地址
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }
}
