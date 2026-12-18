using Snow.Excel;

namespace MXERP.Application.SalesSpus.Services;

/// <summary>
/// 销售产品价格导入格式(对应 Java SalesSpuPriceImportFormat)
/// </summary>
public sealed class SalesSpuPriceImportFormat
{
    /// <summary>
    /// 客户组代码
    /// </summary>
    [ExcelColumn("客户组代码", Required = true)]
    public string CustomerGroupCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品代码
    /// </summary>
    [ExcelColumn("销售产品代码", Required = true)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 价格
    /// </summary>
    [ExcelColumn("价格", Required = true)]
    public decimal Price { get; set; }
}
