namespace MXERP.Application.Common.Contracts;

/// <summary>
/// 成品度数格: 对应 Java 侧 common/contract/EndProduct
/// </summary>
public sealed class EndProductDto
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="degreesType">度数类型(+/- 或 -/-)</param>
    /// <param name="sph">球镜度数</param>
    /// <param name="cyl">柱镜度数</param>
    /// <param name="size">直径尺寸(可空)</param>
    /// <param name="color">颜色(可空)</param>
    /// <param name="qty">数量(可空)</param>
    public EndProductDto(string degreesType, int sph, int cyl, int? size, string? color, double? qty)
    {
        DegreesType = degreesType;
        Sph = sph;
        Cyl = cyl;
        Size = size;
        Color = color;
        Qty = qty;
    }

    /// <summary>
    /// 度数类型
    /// </summary>
    public string DegreesType { get; }

    /// <summary>
    /// 球镜度数
    /// </summary>
    public int Sph { get; }

    /// <summary>
    /// 柱镜度数
    /// </summary>
    public int Cyl { get; }

    /// <summary>
    /// 直径尺寸
    /// </summary>
    public int? Size { get; }

    /// <summary>
    /// 颜色
    /// </summary>
    public string? Color { get; }

    /// <summary>
    /// 数量
    /// </summary>
    public double? Qty { get; }
}
