using MXERP.Common.Excel;

namespace MXERP.Application.Common.Contracts;

/// <summary>
/// 半成品范围(Excel 行模型): 与 Java 侧 common/contract/SemiProductRange 字段顺序一致
/// </summary>
/// <remarks>
/// Java 侧按字段声明顺序反射输出列, 表头取 @Schema(description)(即 Diameter/Base/Add/RLQty...),
/// 读取时同样按表头匹配; 这里把 <see cref="ExcelPropertyAttribute.Name"/> 与 Title 对齐成同一个值,
/// 保证导出的表能被自己读回来。
/// </remarks>
public sealed class SemiProductRangeDto
{
    /// <summary>
    /// 产品代码
    /// </summary>
    [ExcelProperty("SpuCode", Name = "SpuCode")]
    public string? SpuCode { get; set; }

    /// <summary>
    /// 直径
    /// </summary>
    [ExcelProperty("Diameter", Name = "Diameter")]
    public int? Diameter { get; set; }

    /// <summary>
    /// 面弯
    /// </summary>
    [ExcelProperty("Base", Name = "Base")]
    public int? Base { get; set; }

    /// <summary>
    /// ADD
    /// </summary>
    [ExcelProperty("Add", Name = "Add")]
    public int? Add { get; set; }

    /// <summary>
    /// 客户订单号
    /// </summary>
    [ExcelProperty("CustomerOrderCode", Name = "CustomerOrderCode")]
    public string? CustomerOrderCode { get; set; }

    /// <summary>
    /// 数量 RL
    /// </summary>
    [ExcelProperty("RLQty", Name = "RLQty")]
    public double? RlQty { get; set; }

    /// <summary>
    /// 数量 R
    /// </summary>
    [ExcelProperty("RQty", Name = "RQty")]
    public double? RQty { get; set; }

    /// <summary>
    /// 数量 L
    /// </summary>
    [ExcelProperty("LQty", Name = "LQty")]
    public double? LQty { get; set; }
}
