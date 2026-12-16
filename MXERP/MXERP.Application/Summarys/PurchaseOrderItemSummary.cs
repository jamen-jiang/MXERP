namespace MXERP.Application.Summarys
{
    public class PurchaseOrderItemSummary : SkuInfoSummary
    {
        public PurchaseOrderItem PurchaseOrderItem { get; set; } = default!;
    }
}