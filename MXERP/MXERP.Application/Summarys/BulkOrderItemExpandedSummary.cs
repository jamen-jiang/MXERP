namespace MXERP.Application.Summarys
{
    public class BulkOrderItemExpandedSummary
    {
        public BulkOrderItem BulkOrderItem { get; set; } = default!;
        public BulkOrder BulkOrder { get; set; } = default!;
        public Store? Store { get; set; }
        public Company? Company { get; set; }
        public SalesSpu? SalesSpu { get; set; }
        public CustomerSpu? CustomerSpu { get; set; }
        public Spu? Spu { get; set; }
        public Brand? Brand { get; set; }
        public Supplier? Supplier { get; set; }
        public Warehouse? Warehouse { get; set; }
        public IEnumerable<BulkOrderItemSkuSummary> BulkOrderItemSkuSummarys { get; set; } = [];

        /// <summary>
        /// 待出库数量
        /// </summary>
        public double PendingLeaveStockQty { get; set; }
    }
}
