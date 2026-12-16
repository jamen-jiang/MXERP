namespace MXERP.Application.Summarys
{
    public class PurchaseBatchItemSummary : SkuInfoSummary
    {
        public PurchaseBatchItem PurchaseBatchItem { get; set; } = default!;
        public SalesSpu SalesSpu { get; set; } = default!;
        public CustomerSpu CustomerSpu { get; set; } = default!;
        public Brand Brand { get; set; } = default!;

        /// <summary>
        /// 待出库数量
        /// </summary>
        public double PendingLeaveStockQty { get; set; }
    }
}