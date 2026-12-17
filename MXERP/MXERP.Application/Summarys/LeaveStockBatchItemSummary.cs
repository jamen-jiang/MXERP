namespace MXERP.Application.Summarys
{
    public class LeaveStockBatchItemSummary : SkuInfoSummary
    {
        /// <summary>
        /// 出库批次明细
        /// </summary>
        public LeaveStockBatchItem LeaveStockBatchItem { get; set; } = default!;
        /// <summary>
        /// 销售产品
        /// </summary>
        public SalesSpu SalesSpu { get; set; } = default!;
        /// <summary>
        /// 客人产品
        /// </summary>
        public CustomerSpu CustomerSpu { get; set; } = default!;
        /// <summary>
        /// 品牌
        /// </summary>
        public Brand Brand { get; set; } = default!;
    }
}
