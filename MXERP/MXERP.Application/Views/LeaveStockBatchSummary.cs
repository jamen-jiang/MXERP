namespace MXERP.Application.Views
{
    public class LeaveStockBatchSummary
    {
        public LeaveStockBatch LeaveStockBatch { get; set; } = default!;
        public Department Department { get; set; } = default!;
        public Store Store { get; set; } = default!;
        public Company Company { get; set; } = default!;
        public IEnumerable<LeaveStockBatchItemSummary> LeaveStockBatchItemSummarys { get; set; } =
        [];
        public IEnumerable<LeaveStockBatchWorkStepSummary> LeaveStockBatchWorkStepSummarys = [];
        public IEnumerable<LeaveStockBatchTrackingSummary> LeaveStockBatchTrackingSummarys { get; set; } =
        [];
        public IEnumerable<AuditLog> AuditLogs { get; set; } = [];
        public LeaveStockBatchItemSummary LeaveStockBatchItemSummary { get; set; } = default!;
    }
}
