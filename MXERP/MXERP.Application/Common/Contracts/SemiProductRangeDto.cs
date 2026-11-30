using MXERP.Common.Excel;

namespace MXERP.Application.Common.Contracts;

/// <summary>
/// 半成品范围(Excel 行模型): 与 Java 侧 common/contract/SemiProductRange 字段顺序一致
/// </summary>
/// <remarks>
/// Java 侧按字段声明顺序反射输出列, 列名就是字段名; 这里用 <see cref="ExcelPropertyAttribute.Name"/>
/// 把列名固定成同样的 Java 字段名(diameter/base/add/rlQty/rQty/lQty), 保证导出的表能被自己读回来。
/// </remarks>
public sealed class SemiProductRangeDto
{
    /// <summary>
    /// 产品代码
    /// </summary>
    [ExcelProperty("SpuCode", Name = "spuCode")]
    public string? SpuCode { get; set; }

    /// <summary>
    /// 直径
    /// </summary>
    [ExcelProperty("Diameter", Name = "diameter")]
    public int? Diameter { get; set; }

    /// <summary>
    /// 面弯
    /// </summary>
    [ExcelProperty("Base", Name = "base")]
    public int? Base { get; set; }

    /// <summary>
    /// ADD
    /// </summary>
    [ExcelProperty("Add", Name = "add")]
    public int? Add { get; set; }

    /// <summary>
    /// 客户订单号
    /// </summary>
    [ExcelProperty("CustomerOrderCode", Name = "customerOrderCode")]
    public string? CustomerOrderCode { get; set; }

    /// <summary>
    /// 数量 RL
    /// </summary>
    [ExcelProperty("RLQty", Name = "rlQty")]
    public double? RlQty { get; set; }

    /// <summary>
    /// 数量 R
    /// </summary>
    [ExcelProperty("RQty", Name = "rQty")]
    public double? RQty { get; set; }

    /// <summary>
    /// 数量 L
    /// </summary>
    [ExcelProperty("LQty", Name = "lQty")]
    public double? LQty { get; set; }
}
