namespace MXERP.Application.Views
{
    public class LeaveStockBatchTrackingSummary
    {
        public LeaveStockBatchTracking LeaveStockBatchTracking { get; set; } = default!;
        public WorkStep? WorkStep { get; set; }
        public Employee? Employee { get; set; }
        public Department? OutDepartment { get; set; }
        public Department? InDepartment { get; set; }
    }
}