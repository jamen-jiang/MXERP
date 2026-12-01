namespace MXERP.Application.BulkOrders.Services;

/// <summary>
/// 外部批量订单请求(对应 Java ExternalBulkOrderRequest)
/// </summary>
public sealed class ExternalBulkOrderRequest
{
    /// <summary>
    /// 产品类型(可空, 为空默认 EndProduct)
    /// </summary>
    public string? ProductType { get; set; }

    /// <summary>
    /// 客户代码
    /// </summary>
    public string CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户单号
    /// </summary>
    public string CustomerOrderNumber { get; set; } = string.Empty;

    /// <summary>
    /// 公司订单编号(可空)
    /// </summary>
    public string? OrderRef { get; set; }

    /// <summary>
    /// 客户PO号(可空)
    /// </summary>
    public string? CustomerOrderPONumber { get; set; }

    /// <summary>
    /// 客户流水号(可空)
    /// </summary>
    public string? CustomerSerialNumber { get; set; }

    /// <summary>
    /// 运输方式(可空)
    /// </summary>
    public string? TransportWay { get; set; }

    /// <summary>
    /// 预出货时间(可空)
    /// </summary>
    public DateTime? DeliveryOn { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 批量订单明细列表
    /// </summary>
    public List<ExternalBulkOrderDetailRequest> BulkOrderDetails { get; set; } = [];
}
