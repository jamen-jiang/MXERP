using Snow.Excel;

namespace MXERP.Application.SalesSpuOtherAssignItems.Services;

/// <summary>
/// 销售产品其他分配项导入格式
/// </summary>
public sealed class SalesSpuOtherAssignItemImportFormat
{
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
    /// 焗色
    /// </summary>
    [ExcelColumn("焗色", Required = true)]
    public string Coating { get; set; } = string.Empty;

    /// <summary>
    /// 产品代码
    /// </summary>
    [ExcelColumn("产品代码", Required = true)]
    public string SpuCode { get; set; } = string.Empty;

    /// <summary>
    /// 仓库代码
    /// </summary>
    [ExcelColumn("仓库代码", Required = true)]
    public string WarehouseCode { get; set; } = string.Empty;
}
