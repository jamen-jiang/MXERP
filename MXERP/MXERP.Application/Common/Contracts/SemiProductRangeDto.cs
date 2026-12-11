using Snow.Excel;

namespace MXERP.Application.Common.Contracts;

/// <summary>
/// 半成品范围(Excel 行模型)
/// </summary>
/// <remarks>
/// Java 侧按字段声明顺序反射输出列, 表头取 @Schema(description)(即 Diameter/Base/Add/RLQty...),
/// 读取时同样按表头(属性名)匹配; 列名就是属性名, 保证导出的表能被自己读回来。
/// </remarks>
public sealed class SemiProductRangeDto
{
    /// <summary>
    /// 产品代码
    /// </summary>
    [ExcelColumn("SpuCode")]
    public string? SpuCode { get; set; }

    /// <summary>
    /// 直径
    /// </summary>
    [ExcelColumn("Diameter")]
    public int? Diameter { get; set; }

    /// <summary>
    /// 面弯
    /// </summary>
    [ExcelColumn("Base")]
    public int? Base { get; set; }

    /// <summary>
    /// ADD
    /// </summary>
    [ExcelColumn("Add")]
    public int? Add { get; set; }

    /// <summary>
    /// 数量 RL
    /// </summary>
    [ExcelColumn("RLQty")]
    public double? RlQty { get; set; }

    /// <summary>
    /// 数量 R
    /// </summary>
    [ExcelColumn("RQty")]
    public double? RQty { get; set; }

    /// <summary>
    /// 数量 L
    /// </summary>
    [ExcelColumn("LQty")]
    public double? LQty { get; set; }
}
