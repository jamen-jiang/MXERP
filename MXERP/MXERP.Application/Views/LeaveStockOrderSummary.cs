namespace MXERP.Application.Views
{
    public class LeaveStockOrderSummary
    {
        public LeaveStockOrder LeaveStockOrder { get; set; } = default!;
        public IEnumerable<LeaveStockOrderItemSummary> LeaveStockOrderItemViews { get; set; } = [];
        public IEnumerable<AuditLog> AuditLogs { get; set; } = [];

        /// <summary>
        /// 产品列表
        /// </summary>
        public string SkuItems { get; set; } = string.Empty;
    }
}