using Snow.Application.Dtos;

namespace MXERP.Application.SpuBrands.Queries;

/// <summary>
/// 产品品牌响应
/// </summary>
public sealed class SpuBrandDto : AuditedEntityDto
{
    /// <summary>
    /// 品牌代码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 品牌名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }
}
