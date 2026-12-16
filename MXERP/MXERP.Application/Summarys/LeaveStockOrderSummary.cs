namespace MXERP.Application.Summarys
{
    public class LeaveStockOrderSummary
    {
        public LeaveStockOrder LeaveStockOrder { get; set; } = default!;
        public IEnumerable<LeaveStockOrderItemSummary> LeaveStockOrderItemSummarys { get; set; } = [];
        public IEnumerable<AuditLog> AuditLogs { get; set; } = [];

        /// <summary>
        /// 产品列表
        /// </summary>
        public string SkuItems { get; set; } = string.Empty;
    }
}