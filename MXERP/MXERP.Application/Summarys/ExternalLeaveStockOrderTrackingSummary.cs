namespace MXERP.Application.Summarys
{
    public class ExternalLeaveStockOrderTrackingSummary
    {
        public ExternalLeaveStockOrderTracking ExternalLeaveStockOrderTracking { get; set; } = default!;
        public WorkStep WorkStep { get; set; } = default!;
        public Employee Employee { get; set; } = default!;
        public Department OutDepartment { get; set; } = default!;
        public Department InDepartment { get; set; } = default!;
    }
}