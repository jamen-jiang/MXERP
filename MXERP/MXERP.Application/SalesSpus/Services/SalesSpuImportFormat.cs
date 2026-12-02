using System.ComponentModel.DataAnnotations;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;

namespace MXERP.Application.SalesSpus.Services;

/// <summary>
/// 销售产品导入格式(对应 Java 侧 SalesSpuImportFormat)
/// <para>固定列按 ExcelProperty 绑定; 属性列(列名 = 属性 Code)由 IExcelAccessor 按对应范围展开进 <see cref="Attributes"/>。
/// 属性声明顺序即模板列顺序, <see cref="Attributes"/> 的位置就是属性列的插入点。</para>
/// </summary>
public sealed class SalesSpuImportFormat : IExcelAttributeRow
{
    /// <summary>
    /// 客户代码
    /// </summary>
    [ExcelProperty("客户代码")]
    [Required]
    public string? CustomerCode { get; set; }

    /// <summary>
    /// 销售产品代码
    /// </summary>
    [ExcelProperty("销售产品代码")]
    [Required]
    public string? Code { get; set; }

    /// <summary>
    /// 销售产品名称
    /// </summary>
    [ExcelProperty("销售产品名称")]
    [Required]
    public string? Name { get; set; }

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


    /// <inheritdoc />
    /// <summary>
    /// 序列(保留原文, 由调用方按整数解析)
    /// </summary>
    [ExcelProperty("序列")]
    [Required]
    public string? Sequence { get; set; }

    /// <summary>
    /// 产品代码
    /// </summary>
    [ExcelProperty("产品代码")]
    [Required]
    public string? SpuCode { get; set; }

    /// <summary>
    /// 仓库代码
    /// </summary>
    [ExcelProperty("仓库代码")]
    [Required]
    public string? WarehouseCode { get; set; }

    /// <summary>
    /// 是否优先订购(保留原文, 兼容 是/否/Y/N)
    /// </summary>
    [ExcelProperty("是否优先订购")]
    [Required]
    public string? IsPriorityCustomized { get; set; }

    /// <summary>
    /// 工序代码(多个则以逗号隔开)
    /// </summary>
    [ExcelProperty("工序(多个则以逗号隔开)")]
    public string? WorkStepCodes { get; set; }

    /// <inheritdoc />
    public Dictionary<string, object?> Attributes { get; } = [];
}
