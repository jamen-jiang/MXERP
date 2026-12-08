namespace MXERP.Application.Views
{
    public class RetailOrderTrackingView
    {
        public RetailOrderTracking RetailOrderTracking { get; set; } = default!;
        public RetailOrderView RetailOrderView { get; set; } = default!;
        public RetailOrderWorkStep RetailOrderWorkStep { get; set; } = default!;
        public Employee Employee { get; set; } = default!;
        public Department OutDepartment { get; set; } = default!;
        public Department InDepartment { get; set; } = default!;
    }

    public class RetailOrderTrackingMainView
    {
        public RetailOrderTracking RetailOrderTracking { get; set; } = default!;
        public RetailOrderWorkStep RetailOrderWorkStep { get; set; } = default!;
        public Employee Employee { get; set; } = default!;
        public Department OutDepartment { get; set; } = default!;
        public Department InDepartment { get; set; } = default!;
    }
}