using Snow.Excel;

namespace MXERP.Application.SalesSpus.Services;

/// <summary>
/// 销售产品导入格式(对应 Java 侧 SalesSpuImportFormat)
/// <para>固定列按 ExcelColumn 绑定; 属性列(列名 = 属性 Code)由 ExcelAttributeColumns 按对应范围展开进 <see cref="Attributes"/>。
/// 属性声明顺序即模板列顺序, <see cref="Attributes"/> 的位置就是属性列的插入点。</para>
/// </summary>
public sealed class SalesSpuImportFormat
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
    /// 销售产品名称
    /// </summary>
    [ExcelColumn("销售产品名称", Required = true)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品描述
    /// </summary>
    [ExcelColumn("销售产品描述")]
    public string? Description { get; set; }

    /// <summary>
    /// 批量订单包装信息
    /// </summary>
    [ExcelColumn("批量订单包装信息")]
    public string? BulkOrderPacketInfo { get; set; }

    /// <summary>
    /// 散镜订单包装信息
    /// </summary>
    [ExcelColumn("散镜订单包装信息")]
    public string? RetailOrderPacketInfo { get; set; }


    /// <summary>
    /// 序列(输入适配: 保留原文, 由调用方按整数解析; Java 侧为 Integer)
    /// </summary>
    [ExcelColumn("序列", Required = true)]
    public string? Sequence { get; set; }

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

    /// <summary>
    /// 是否优先订购(输入适配: 保留原文, 兼容 是/否/Y/N; Java 侧为 Boolean)
    /// </summary>
    [ExcelColumn("是否优先订购", Required = true)]
    public string? IsPriorityCustomized { get; set; }

    /// <summary>
    /// 工序代码(多个则以逗号隔开)
    /// </summary>
    [ExcelColumn("工序(多个则以逗号隔开)")]
    public string? WorkStepCodes { get; set; }

    /// <summary>
    /// 属性字典
    /// </summary>
    [DynamicColumn]
    public Dictionary<string, object?> Attributes { get; } = [];
}
