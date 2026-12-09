namespace MXERP.Application.Views
{
    public class RetailOrderWorkStepView
    {
        public RetailOrderWorkStep WorkStep { get; set; } = default!;
        public RetailOrderWorkStep? PrevWorkStep { get; set; }
        public RetailOrderWorkStep? NextWorkStep { get; set; }
        public DepartmentView? DepartmentView { get; set; }
    }
}
