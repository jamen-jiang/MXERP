namespace MXERP.Application.Views
{
    public class ExternalRetailOrderTrackingView
    {
        public ExternalRetailOrderTracking ExternalRetailOrderTracking { get; set; } = default!;
        public RetailOrderWorkStep RetailOrderWorkStep { get; set; } = default!;
        public Employee Employee { get; set; } = default!;
        public Department OutDepartment { get; set; } = default!;
        public Department InDepartment { get; set; } = default!;
    }
}