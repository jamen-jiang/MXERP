namespace MXERP.Application.Views
{
    public class WorkStepView
    {
        public WorkStep WorkStep { get; set; } = default!;
        public WorkStep? PrevWorkStep { get; set; }
        public WorkStep? NextWorkStep { get; set; }
        public DepartmentView? DepartmentView { get; set; }
    }
}