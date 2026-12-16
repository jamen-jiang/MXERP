namespace MXERP.Application.Summarys
{
    public class LeaveStockBatchSummary
    {
        public LeaveStockBatch LeaveStockBatch { get; set; } = default!;
        public Department Department { get; set; } = default!;
        public Store Store { get; set; } = default!;
        public Company Company { get; set; } = default!;
        public IEnumerable<LeaveStockBatchSpuSummary> LeaveStockBatchSpuSummarys { get; set; } = [];
        public IEnumerable<LeaveStockBatchItemSummary> LeaveStockBatchItemSummarys { get; set; } =
        [];
        public IEnumerable<LeaveStockBatchWorkStepSummary> LeaveStockBatchWorkStepSummarys { get; set; } =
        [];
        public IEnumerable<LeaveStockBatchTrackingSummary> LeaveStockBatchTrackingSummarys { get; set; } =
        [];
        public IEnumerable<AuditLog> AuditLogs { get; set; } = [];
    }
}
