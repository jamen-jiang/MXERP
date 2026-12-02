using MXERP.Common.Excel;

namespace MXERP.Application.Common.Contracts;

/// <summary>
/// 半成品范围(Excel 行模型): 与 Java 侧 common/contract/SemiProductRange 字段顺序一致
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
    [ExcelProperty("SpuCode")]
    public string? SpuCode { get; set; }

    /// <summary>
    /// 直径
    /// </summary>
    [ExcelProperty("Diameter")]
    public int? Diameter { get; set; }

    /// <summary>
    /// 面弯
    /// </summary>
    [ExcelProperty("Base")]
    public int? Base { get; set; }

    /// <summary>
    /// ADD
    /// </summary>
    [ExcelProperty("Add")]
    public int? Add { get; set; }

    /// <summary>
    /// 客户订单号
    /// </summary>
    [ExcelProperty("CustomerOrderCode")]
    public string? CustomerOrderCode { get; set; }

    /// <summary>
    /// 数量 RL
    /// </summary>
    [ExcelProperty("RLQty")]
    public double? RlQty { get; set; }

    /// <summary>
    /// 数量 R
    /// </summary>
    [ExcelProperty("RQty")]
    public double? RQty { get; set; }

    /// <summary>
    /// 数量 L
    /// </summary>
    [ExcelProperty("LQty")]
    public double? LQty { get; set; }
}
