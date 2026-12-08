namespace MXERP.Application.Views
{
    public class LeaveStockBatchView
    {
        public LeaveStockBatch LeaveStockBatch { get; set; } = default!;
        public Department Department { get; set; } = default!;
        public Store Store { get; set; } = default!;
        public Company Company { get; set; } = default!;
        public List<LeaveStockBatchItemView> LeaveStockBatchItemViews { get; set; } = [];
        public IEnumerable<LeaveStockBatchWorkStepView> LeaveStockBatchWorkStepViews = [];
        public List<LeaveStockBatchTrackingView> LeaveStockBatchTrackingViews { get; set; } = [];
        public IEnumerable<AuditLog> AuditLogs { get; set; } = [];
        public LeaveStockBatchItemView LeaveStockBatchItemView { get; set; } = default!;

        /// <summary>
        /// 产品列表
        /// </summary>
        public string SkuItems { get; set; } = string.Empty;
    }
}