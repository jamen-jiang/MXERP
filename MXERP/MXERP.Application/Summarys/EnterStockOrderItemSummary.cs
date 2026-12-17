namespace MXERP.Application.Summarys
{
    public class EnterStockOrderItemSummary : SkuInfoSummary
    {
        /// <summary>
        /// 入库单明细
        /// </summary>
        public EnterStockOrderItem EnterStockOrderItem { get; set; } = default!;
    }
}