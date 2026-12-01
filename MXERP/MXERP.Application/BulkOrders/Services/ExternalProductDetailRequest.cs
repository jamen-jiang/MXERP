namespace MXERP.Application.BulkOrders.Services;

/// <summary>
/// 外部产品明细请求(对应 Java ExternalProductDetailRequest)
/// </summary>
public sealed class ExternalProductDetailRequest
{
    /// <summary>
    /// SPH(可空)
    /// </summary>
    public int? Sph { get; set; }

    /// <summary>
    /// CYL(可空)
    /// </summary>
    public int? Cyl { get; set; }

    /// <summary>
    /// 眼睛类型(R、L、RL)(可空)
    /// </summary>
    public string? EyeType { get; set; }

    /// <summary>
    /// 直径(可空)
    /// </summary>
    public int? Diameter { get; set; }

    /// <summary>
    /// 面弯(可空)
    /// </summary>
    public int? Base { get; set; }

    /// <summary>
    /// Add(可空)
    /// </summary>
    public int? Add { get; set; }

    /// <summary>
    /// CustomerOrderCode(可空)
    /// </summary>
    public string? CustomerOrderCode { get; set; }

    /// <summary>
    /// 数量
    /// </summary>
    public int Qty { get; set; }
}
