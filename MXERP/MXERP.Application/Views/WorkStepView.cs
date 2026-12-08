namespace MXERP.Application.Views
{
    public class WorkStepView
    {
        public WorkStep WorkStep { get; set; } = default!;
        public WorkStep PrevWorkStep { get; set; } = default!;
        public WorkStep NextWorkStep { get; set; } = default!;
        public DepartmentView DepartmentView { get; set; } = default!;
    }
}