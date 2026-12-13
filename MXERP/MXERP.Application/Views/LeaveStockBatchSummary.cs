namespace MXERP.Application.Views
{
    public class LeaveStockBatchSummary
    {
        public LeaveStockBatch LeaveStockBatch { get; set; } = default!;
        public Department Department { get; set; } = default!;
        public Store Store { get; set; } = default!;
        public Company Company { get; set; } = default!;
        public List<LeaveStockBatchItemSummary> LeaveStockBatchItemViews { get; set; } = [];
        public IEnumerable<LeaveStockBatchWorkStepSummary> LeaveStockBatchWorkStepViews = [];
        public List<LeaveStockBatchTrackingSummary> LeaveStockBatchTrackingViews { get; set; } = [];
        public IEnumerable<AuditLog> AuditLogs { get; set; } = [];
        public LeaveStockBatchItemSummary LeaveStockBatchItemSummary { get; set; } = default!;

        /// <summary>
        /// 产品列表
        /// </summary>
        public string SkuItems { get; set; } = string.Empty;
    }
}