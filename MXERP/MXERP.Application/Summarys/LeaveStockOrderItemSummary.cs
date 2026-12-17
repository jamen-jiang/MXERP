namespace MXERP.Application.Summarys
{
    public class LeaveStockOrderItemSummary : SkuInfoSummary
    {
        /// <summary>
        /// 出库单明细
        /// </summary>
        public LeaveStockOrderItem LeaveStockOrderItem { get; set; } = default!;
    }
}