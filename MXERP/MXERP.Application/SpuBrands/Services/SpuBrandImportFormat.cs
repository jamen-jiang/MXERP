using Snow.Excel;

namespace MXERP.Application.SpuBrands.Services;

/// <summary>
/// 产品品牌导入格式
/// </summary>
public sealed class SpuBrandImportFormat
{
    /// <summary>
    /// 品牌代码
    /// </summary>
    [ExcelColumn("品牌代码", Required = true)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 品牌名称
    /// </summary>
    [ExcelColumn("品牌名称", Required = true)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 备注(可空)
    /// </summary>
    [ExcelColumn("备注")]
    public string? Remark { get; set; }
}
