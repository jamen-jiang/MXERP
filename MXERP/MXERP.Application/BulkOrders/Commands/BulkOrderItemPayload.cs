using MXERP.Domain.BulkOrderItems;

namespace MXERP.Application.BulkOrders.Commands;

/// <summary>
/// 批量订单项(对应 Java BulkOrderItemPayload)
/// </summary>
public sealed class BulkOrderItemPayload
{
    /// <summary>
    /// 构造器
    /// </summary>
    public BulkOrderItemPayload()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="salesSpuCode">销售产品代码(可空)</param>
    /// <param name="customerSpuId">客人产品Id(可空)</param>
    /// <param name="customerSpuCode">客人产品代码(可空)</param>
    /// <param name="packetInfo">包装信息(可空)</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="skuInfos">销售SKU行列表(可空)</param>
    /// <param name="attachmentIds">附件Id集合(可空)</param>
    /// <param name="attachments">附件集合(可空)</param>
    public BulkOrderItemPayload(long salesSpuId, string? salesSpuCode, long? customerSpuId, string? customerSpuCode, string? packetInfo, string? remark, List<BulkOrderItemSalesSkuPayload>? skuInfos, List<long>? attachmentIds, Dictionary<string, byte[]>? attachments)
    {
        SalesSpuId = salesSpuId;
        SalesSpuCode = salesSpuCode;
        CustomerSpuId = customerSpuId;
        CustomerSpuCode = customerSpuCode;
        PacketInfo = packetInfo;
        Remark = remark;
        SkuInfos = skuInfos ?? [];
        AttachmentIds = attachmentIds;
        Attachments = attachments;
    }

    /// <summary>
    /// 销售产品Id
    /// </summary>
    public long SalesSpuId { get; set; }

    /// <summary>
    /// 销售产品代码(可空)
    /// </summary>
    public string? SalesSpuCode { get; set; }

    /// <summary>
    /// 客人产品Id(可空)
    /// </summary>
    public long? CustomerSpuId { get; set; }

    /// <summary>
    /// 客人产品代码(可空)
    /// </summary>
    public string? CustomerSpuCode { get; set; }

    /// <summary>
    /// 包装信息(可空)
    /// </summary>
    public string? PacketInfo { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 销售SKU行列表
    /// </summary>
    public List<BulkOrderItemSalesSkuPayload> SkuInfos { get; set; } = [];

    /// <summary>
    /// 附件Id集合(可空)
    /// </summary>
    public List<long>? AttachmentIds { get; set; }

    /// <summary>
    /// 附件集合(可空)
    /// </summary>
    public Dictionary<string, byte[]>? Attachments { get; set; }

    /// <summary>
    /// 转换为领域数据
    /// </summary>
    /// <returns>销售SKU行数据列表</returns>
    public List<BulkOrderItemSalesSkuData> ToSalesSkuData()
    {
        return SkuInfos.Select(x => x.ToData()).ToList();
    }
}
