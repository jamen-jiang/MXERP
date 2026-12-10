using Snow.Excel;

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
    [ExcelColumn("代码", Required = true)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 名称
    /// </summary>
    [ExcelColumn("名称", Required = true)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 镜袋编号
    /// </summary>
    [ExcelColumn("镜袋编号")]
    public string? BagNumber { get; set; }

    /// <summary>
    /// 公司代码
    /// </summary>
    [ExcelColumn("公司代码", Required = true)]
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品代码
    /// </summary>
    [ExcelColumn("销售产品代码", Required = true)]
    public string SalesSpuCode { get; set; } = string.Empty;

    /// <summary>
    /// 品牌代码
    /// </summary>
    [ExcelColumn("品牌代码", Required = true)]
    public string BrandCode { get; set; } = string.Empty;
}
