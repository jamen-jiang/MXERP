namespace MXERP.Application.Summarys
{
    public class WorkStepSummary
    {
        public WorkStep WorkStep { get; set; } = default!;
        public WorkStep PrevWorkStep { get; set; } = default!;
        public WorkStep NextWorkStep { get; set; } = default!;
        public DepartmentSummary DepartmentSummary { get; set; } = default!;
    }
}
