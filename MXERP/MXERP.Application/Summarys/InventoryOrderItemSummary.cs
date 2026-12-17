namespace MXERP.Application.Summarys
{
    public class InventoryOrderItemSummary : SkuInfoSummary
    {
        /// <summary>
        /// 库存订单明细
        /// </summary>
        public InventoryOrderItem InventoryOrderItem { get; set; } = default!;
    }
}