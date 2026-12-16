namespace MXERP.Application.Summarys
{
    public class RetailOrderTrackingSummary
    {
        public RetailOrderTracking RetailOrderTracking { get; set; } = default!;
        public RetailOrderSummary RetailOrderSummary { get; set; } = default!;
        public RetailOrderWorkStep RetailOrderWorkStep { get; set; } = default!;
        public Employee Employee { get; set; } = default!;
        public Department OutDepartment { get; set; } = default!;
        public Department InDepartment { get; set; } = default!;
    }

    public class RetailOrderTrackingMainSummary
    {
        public RetailOrderTracking RetailOrderTracking { get; set; } = default!;
        public RetailOrderWorkStep RetailOrderWorkStep { get; set; } = default!;
        public Employee Employee { get; set; } = default!;
        public Department OutDepartment { get; set; } = default!;
        public Department InDepartment { get; set; } = default!;
    }
}