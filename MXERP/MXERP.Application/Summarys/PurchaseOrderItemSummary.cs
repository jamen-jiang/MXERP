namespace MXERP.Application.Summarys
{
    public class PurchaseOrderItemSummary : SkuInfoSummary
    {
        /// <summary>
        /// 采购订单明细
        /// </summary>
        public PurchaseOrderItem PurchaseOrderItem { get; set; } = default!;
    }
}