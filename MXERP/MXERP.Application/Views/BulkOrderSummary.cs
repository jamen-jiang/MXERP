namespace MXERP.Application.Views
{
    public class BulkOrderSummary
    {
        public BulkOrder BulkOrder { get; set; } = default!;
        public Store Store { get; set; } = default!;
        public Company Company { get; set; } = default!;
        public IEnumerable<BulkOrderItemSummary> BulkOrderItemViews { get; set; } = [];
        public IEnumerable<AuditLog> AuditLogs { get; set; } = [];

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