namespace MXERP.Application.Summarys
{
    public class RetailOrderWorkStepSummary
    {
        public RetailOrderWorkStep WorkStep { get; set; } = default!;
        public RetailOrderWorkStep? PrevWorkStep { get; set; }
        public RetailOrderWorkStep? NextWorkStep { get; set; }
        public DepartmentSummary? DepartmentSummary { get; set; }
    }
}
