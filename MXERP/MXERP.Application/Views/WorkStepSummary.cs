namespace MXERP.Application.Views
{
    public class WorkStepSummary
    {
        public WorkStep WorkStep { get; set; } = default!;
        public WorkStep? PrevWorkStep { get; set; }
        public WorkStep? NextWorkStep { get; set; }
        public DepartmentSummary? DepartmentSummary { get; set; }
    }
}