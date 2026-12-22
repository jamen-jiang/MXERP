namespace MXERP.Application.Summarys
{
    public class BulkOrderSummary
    {
        /// <summary>
        /// 批量订单
        /// </summary>
        public BulkOrder BulkOrder { get; set; } = default!;

        /// <summary>
        /// 门店
        /// </summary>
        public Store Store { get; set; } = default!;

        /// <summary>
        /// 客户分组
        /// </summary>
        public CustomerGroup CustomerGroup { get; set; } = default!;

        /// <summary>
        /// 批量订单明细汇总列表
        /// </summary>
        public IEnumerable<BulkOrderItemSummary> BulkOrderItemSummarys { get; set; } = [];

        /// <summary>
        /// 审核日志
        /// </summary>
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
