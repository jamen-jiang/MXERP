namespace MXERP.Application.Views
{
    public class ExternalRetailOrderTrackingView
    {
        public ExternalRetailOrderTracking ExternalRetailOrderTracking { get; set; } = default!;
        public RetailOrderWorkStep? RetailOrderWorkStep { get; set; }
        public Employee? Employee { get; set; }
        public Department? OutDepartment { get; set; }
        public Department? InDepartment { get; set; }
    }
}
