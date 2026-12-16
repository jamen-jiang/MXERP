namespace MXERP.Application.Summarys
{
    public class InventoryOrderItemSummary : SkuInfoSummary
    {
        public InventoryOrderItem InventoryOrderItem { get; set; } = default!;
    }
}