namespace MXERP.Application.Summarys
{
    public class BulkOrderSummary
    {
        public BulkOrder BulkOrder { get; set; } = default!;
        public Store? Store { get; set; }
        public Company? Company { get; set; }
        public IEnumerable<BulkOrderItemSummary> BulkOrderItemSummarys { get; set; } = [];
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
