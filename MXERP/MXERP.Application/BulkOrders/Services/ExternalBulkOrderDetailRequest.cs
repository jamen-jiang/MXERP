namespace MXERP.Application.BulkOrders.Services;

/// <summary>
/// 外部批量订单明细请求(对应 Java ExternalBulkOrderDetailRequest)
/// </summary>
public sealed class ExternalBulkOrderDetailRequest
{
    /// <summary>
    /// 销售镜种代码
    /// </summary>
    public string SalesLensCode { get; set; } = string.Empty;

    /// <summary>
    /// 客人镜种代码(可空)
    /// </summary>
    public string? CustomerLensCode { get; set; }

    /// <summary>
    /// 包装信息(可空)
    /// </summary>
    public string? PacketInfo { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 产品明细列表
    /// </summary>
    public List<ExternalProductDetailRequest> ProductDetails { get; set; } = [];
}
