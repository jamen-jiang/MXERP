namespace MXERP.Application.Views
{
    public class BulkOrderItemExpandedSummary
    {
        public BulkOrderItem BulkOrderItem { get; set; } = default!;
        public SalesSpuSummary SalesSpuSummary { get; set; } = default!;
        public CustomerSpu CustomerSpu { get; set; } = default!;
        public Brand Brand { get; set; } = default!;
        public SpuSummary SpuSummary { get; set; } = default!;
        public Warehouse Warehouse { get; set; } = default!;
        public BulkOrder BulkOrder { get; set; } = default!;
        public Store Store { get; set; } = default!;
        public Company Company { get; set; } = default!;
        public IEnumerable<BulkOrderItemSkuSummary> BulkOrderItemSkuViews { get; set; } = [];
        public IEnumerable<long>? AttachmentIds { get; set; }

        /// <summary>
        /// 待出库数量
        /// </summary>
        public double PendingLeaveStockQty { get; set; }

        ///// <summary>
        ///// 待采购数量
        ///// </summary>
        //public double PendingPurchaseQty { get; set; }

        ///// <summary>
        ///// 已采购数量
        ///// </summary>
        //public double PurchaseQty { get; set; }
    }
}
