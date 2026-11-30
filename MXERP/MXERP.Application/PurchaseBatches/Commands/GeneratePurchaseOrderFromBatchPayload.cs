using MXERP.Application.PurchaseOrders.Commands;

namespace MXERP.Application.PurchaseBatches.Commands;

/// <summary>
/// 从采购批次生成采购单明细载荷
/// </summary>
public sealed class GeneratePurchaseOrderFromBatchPayload
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="purchaseBatchId">采购批次Id</param>
    /// <param name="skuInfos">采购单产品明细</param>
    public GeneratePurchaseOrderFromBatchPayload(long purchaseBatchId, List<PurchaseOrderItemPayload> skuInfos)
    {
        PurchaseBatchId = purchaseBatchId;
        SkuInfos = skuInfos ?? [];
    }

    /// <summary>
    /// 采购批次Id
    /// </summary>
    public long PurchaseBatchId { get; private set; }

    /// <summary>
    /// 采购单产品明细
    /// </summary>
    public List<PurchaseOrderItemPayload> SkuInfos { get; private set; }
}
