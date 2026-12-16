namespace MXERP.Application.Summarys
{
    public class ExternalRetailOrderTrackingSummary
    {
        public ExternalRetailOrderTracking ExternalRetailOrderTracking { get; set; } = default!;
        public RetailOrderWorkStep? RetailOrderWorkStep { get; set; }
        public Employee? Employee { get; set; }
        public Department? OutDepartment { get; set; }
        public Department? InDepartment { get; set; }
    }
}
