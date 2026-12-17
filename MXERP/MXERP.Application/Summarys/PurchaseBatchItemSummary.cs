namespace MXERP.Application.Summarys
{
    public class PurchaseBatchItemSummary : SkuInfoSummary
    {
        /// <summary>
        /// 采购批次明细
        /// </summary>
        public PurchaseBatchItem PurchaseBatchItem { get; set; } = default!;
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

        /// <summary>
        /// 待出库数量
        /// </summary>
        public double PendingLeaveStockQty { get; set; }
    }
}