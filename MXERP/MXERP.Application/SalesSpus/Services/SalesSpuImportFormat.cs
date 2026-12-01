using MXERP.Common.Excel;

namespace MXERP.Application.SalesSpus.Services;

/// <summary>
/// 销售产品导入格式(对应 Java SalesSpuImportFormat)
/// <para>属性列按属性表动态展开, 不进本类型; 导入时用 ReadRawExcel 逐行取。</para>
/// </summary>
public sealed class SalesSpuImportFormat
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
    /// 销售产品名称
    /// </summary>
    [ExcelProperty("销售产品名称", Required = true)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品描述
    /// </summary>
    [ExcelProperty("销售产品描述")]
    public string? Description { get; set; }

    /// <summary>
    /// 批量订单包装信息
    /// </summary>
    [ExcelProperty("批量订单包装信息")]
    public string? BulkOrderPacketInfo { get; set; }

    /// <summary>
    /// 散镜订单包装信息
    /// </summary>
    [ExcelProperty("散镜订单包装信息")]
    public string? RetailOrderPacketInfo { get; set; }

    /// <summary>
    /// 序列
    /// </summary>
    [ExcelProperty("序列", Required = true)]
    public int? Sequence { get; set; }

    /// <summary>
    /// 产品代码
    /// </summary>
    [ExcelProperty("产品代码", Required = true)]
    public string SpuCode { get; set; } = string.Empty;

    /// <summary>
    /// 仓库代码
    /// </summary>
    [ExcelProperty("仓库代码", Required = true)]
    public string WarehouseCode { get; set; } = string.Empty;

    /// <summary>
    /// 是否优先订购
    /// </summary>
    [ExcelProperty("是否优先订购", Required = true)]
    public bool? IsPriorityCustomized { get; set; }

    /// <summary>
    /// 工序(多个以逗号隔开)
    /// </summary>
    [ExcelProperty("工序(多个则以逗号隔开)")]
    public string? WorkStepCodes { get; set; }
}
