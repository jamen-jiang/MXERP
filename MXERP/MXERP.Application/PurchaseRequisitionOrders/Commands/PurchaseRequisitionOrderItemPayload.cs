namespace MXERP.Application.PurchaseRequisitionOrders.Commands;

/// <summary>
/// 申购单项载荷
/// </summary>
/// <remarks>
/// 对应 Java 侧 PurchaseRequisitionOrderItemPayload。
/// </remarks>
public sealed class PurchaseRequisitionOrderItemPayload
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="skuId">产品SkuId</param>
    /// <param name="isFirst">是否首次采购(可空, 默认 false)</param>
    /// <param name="qty">数量</param>
    /// <param name="weeklyUsage">周用量</param>
    /// <param name="currentQty">现有库存</param>
    /// <param name="purpose">用途</param>
    /// <param name="mustDeliveryOn">要求交期时间</param>
    /// <param name="deliveryAddress">交货地址(可空)</param>
    /// <param name="deliveryOn">交货时间(可空)</param>
    /// <param name="remark">备注(可空)</param>
    public PurchaseRequisitionOrderItemPayload(
        long skuId,
        bool? isFirst,
        double qty,
        double weeklyUsage,
        double currentQty,
        string purpose,
        DateTime mustDeliveryOn,
        string? deliveryAddress,
        DateTime? deliveryOn,
        string? remark)
    {
        SkuId = skuId;
        IsFirst = isFirst ?? false;
        Qty = qty;
        WeeklyUsage = weeklyUsage;
        CurrentQty = currentQty;
        Purpose = purpose;
        MustDeliveryOn = mustDeliveryOn;
        DeliveryAddress = deliveryAddress;
        DeliveryOn = deliveryOn;
        Remark = remark;
    }

    /// <summary>
    /// 产品SkuId
    /// </summary>
    public long SkuId { get; private set; }

    /// <summary>
    /// 是否首次采购
    /// </summary>
    public bool IsFirst { get; private set; }

    /// <summary>
    /// 数量
    /// </summary>
    public double Qty { get; private set; }

    /// <summary>
    /// 周用量
    /// </summary>
    public double WeeklyUsage { get; private set; }

    /// <summary>
    /// 现有库存
    /// </summary>
    public double CurrentQty { get; private set; }

    /// <summary>
    /// 用途
    /// </summary>
    public string Purpose { get; private set; }

    /// <summary>
    /// 要求交期时间
    /// </summary>
    public DateTime MustDeliveryOn { get; private set; }

    /// <summary>
    /// 交货地址(可空)
    /// </summary>
    public string? DeliveryAddress { get; private set; }

    /// <summary>
    /// 交货时间(可空)
    /// </summary>
    public DateTime? DeliveryOn { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }
}
