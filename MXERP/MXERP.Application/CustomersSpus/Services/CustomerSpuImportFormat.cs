using System.ComponentModel.DataAnnotations;
using MXERP.Common.Excel;

namespace MXERP.Application.CustomersSpus.Services;

/// <summary>
/// 客人产品导入格式(对应 Java CustomerSpuImportFormat)
/// <para>注意: 模板里没有产品类型列, 产品类型由接口的 productType 参数传入。</para>
/// </summary>
public sealed class CustomerSpuImportFormat
{
    /// <summary>
    /// 代码
    /// </summary>
    [ExcelProperty("代码")]
    [Required]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 名称
    /// </summary>
    [ExcelProperty("名称")]
    [Required]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 镜袋编号
    /// </summary>
    [ExcelProperty("镜袋编号")]
    public string? BagNumber { get; set; }

    /// <summary>
    /// 公司代码
    /// </summary>
    [ExcelProperty("公司代码")]
    [Required]
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品代码
    /// </summary>
    [ExcelProperty("销售产品代码")]
    [Required]
    public string SalesSpuCode { get; set; } = string.Empty;

    /// <summary>
    /// 品牌代码
    /// </summary>
    [ExcelProperty("品牌代码")]
    [Required]
    public string BrandCode { get; set; } = string.Empty;
}
