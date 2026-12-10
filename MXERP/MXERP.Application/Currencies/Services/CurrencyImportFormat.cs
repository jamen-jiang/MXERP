using Snow.Excel;

namespace MXERP.Application.Currencies.Services;

/// <summary>
/// 币种导入格式: 与 Java 侧 CurrencyImportFormat 字段一致
/// </summary>
public sealed class CurrencyImportFormat
{
    /// <summary>
    /// 币种代码
    /// </summary>
    [ExcelColumn("币种代码", Required = true)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 币种名称
    /// </summary>
    [ExcelColumn("币种名称", Required = true)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 币种符号
    /// </summary>
    [ExcelColumn("币种符号", Required = true)]
    public string Symbol { get; set; } = string.Empty;

    /// <summary>
    /// 汇率
    /// </summary>
    [ExcelColumn("汇率", Required = true)]
    public decimal AcceptRate { get; set; }

    /// <summary>
    /// 调整率
    /// </summary>
    [ExcelColumn("调整率", Required = true)]
    public decimal AdjustRate { get; set; }

    /// <summary>
    /// 是否本位币
    /// </summary>
    [ExcelColumn("是否本位币")]
    public bool? IsStandard { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    [ExcelColumn("是否启用")]
    public bool? IsEnable { get; set; }
}
