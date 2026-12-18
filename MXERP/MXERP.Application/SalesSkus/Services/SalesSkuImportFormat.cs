using Snow.Excel;

namespace MXERP.Application.SalesSkus.Services;

/// <summary>
/// 销售SKU 导入格式(对应 Java 侧 SalesSkuImportFormat)
/// <para>固定列按 ExcelColumn 绑定; 属性列(列名 = 属性 Code)由 ExcelAttributeColumns 按对应范围展开进 <see cref="Attributes"/>。
/// 属性声明顺序即模板列顺序, <see cref="Attributes"/> 的位置就是属性列的插入点。</para>
/// </summary>
public sealed class SalesSkuImportFormat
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
    public string SalesSpuCode { get; set; } = string.Empty;

    /// <summary>
    /// OPC
    /// </summary>
    [ExcelColumn("OPC")]
    public string? Opc { get; set; }


    /// <summary>
    /// 属性字典
    /// </summary>
    [DynamicColumn]
    public Dictionary<string, object?> Attributes { get; } = [];
}
