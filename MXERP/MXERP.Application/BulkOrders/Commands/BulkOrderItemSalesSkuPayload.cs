using MXERP.Application.Common.Commands;
using MXERP.Domain.BulkOrderItems;

namespace MXERP.Application.BulkOrders.Commands;

/// <summary>
/// 批量订单项销售SKU行(对应 Java BulkOrderItemSalesSkuPayload)
/// </summary>
public sealed class BulkOrderItemSalesSkuPayload
{
    /// <summary>
    /// 构造器
    /// </summary>
    public BulkOrderItemSalesSkuPayload()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="skuAttributes">SKU属性(可空)</param>
    /// <param name="otherAttributes">其他属性(可空)</param>
    /// <param name="qty">数量</param>
    public BulkOrderItemSalesSkuPayload(SpecAttributesPayload? skuAttributes, SortedDictionary<string, object?>? otherAttributes, double qty)
    {
        SpecAttributes = skuAttributes;
        OtherAttributes = otherAttributes;
        Qty = qty;
    }

    /// <summary>
    /// SKU属性(可空)
    /// </summary>
    public SpecAttributesPayload? SpecAttributes { get; set; }

    /// <summary>
    /// 其他属性(可空)
    /// </summary>
    public SortedDictionary<string, object?>? OtherAttributes { get; set; }

    /// <summary>
    /// 数量
    /// </summary>
    public double Qty { get; set; }

    /// <summary>
    /// 转换为领域数据
    /// </summary>
    /// <returns>销售SKU行数据</returns>
    public BulkOrderItemSalesSkuData ToData()
    {
        return new BulkOrderItemSalesSkuData(SpecAttributes?.ToValueObject(), OtherAttributes, Qty);
    }
}
