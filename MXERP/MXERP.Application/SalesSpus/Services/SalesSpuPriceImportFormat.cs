using MXERP.Common.Excel;

namespace MXERP.Application.SalesSpus.Services;

/// <summary>
/// 销售产品价格导入格式(对应 Java SalesSpuPriceImportFormat)
/// </summary>
public sealed class SalesSpuPriceImportFormat
{
    /// <summary>
    /// 客户代码
    /// </summary>
    [ExcelProperty("客户代码", Required = true)]
    public string CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品代码
    /// </summary>
    [ExcelProperty("销售产品代码", Required = true)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 价格
    /// </summary>
    [ExcelProperty("价格", Required = true)]
    public decimal Price { get; set; }
}
