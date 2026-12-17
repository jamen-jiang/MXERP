namespace MXERP.Application.Summarys
{
    public class LeaveStockOrderSummary
    {
        /// <summary>
        /// 出库单
        /// </summary>
        public LeaveStockOrder LeaveStockOrder { get; set; } = default!;
        /// <summary>
        /// 出库单明细汇总列表
        /// </summary>
        public IEnumerable<LeaveStockOrderItemSummary> LeaveStockOrderItemSummarys { get; set; } = [];
        /// <summary>
        /// 审核日志
        /// </summary>
        public IEnumerable<AuditLog> AuditLogs { get; set; } = [];

        /// <summary>
        /// 产品列表
        /// </summary>
        public string SkuItems { get; set; } = string.Empty;
    }
}