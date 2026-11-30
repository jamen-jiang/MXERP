using MXERP.Application.Common.Contracts;

namespace MXERP.Application.PurchaseOrders.Queries;

/// <summary>
/// 采购单产品项响应: 对应 Java 侧 PurchaseOrderItemResponse(extends SkuInfoResponse)
/// </summary>
public sealed class PurchaseOrderItemDto : SkuInfoDto
{
    /// <summary>
    /// 采购单Id
    /// </summary>
    public long PurchaseOrderId { get; set; }

    /// <summary>
    /// 单位
    /// </summary>
    public string? Unit { get; set; }

    /// <summary>
    /// 税率(可空)
    /// </summary>
    public decimal? TaxRate { get; set; }

    /// <summary>
    /// 打折(可空)
    /// </summary>
    public double? Discount { get; set; }

    /// <summary>
    /// 金额
    /// </summary>
    public decimal Money { get; set; }
}
