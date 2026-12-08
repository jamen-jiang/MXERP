namespace MXERP.Application.Views
{
    public class RetailOrderWorkStepView
    {
        public RetailOrderWorkStep WorkStep { get; set; } = default!;
        public RetailOrderWorkStep PrevWorkStep { get; set; } = default!;
        public RetailOrderWorkStep NextWorkStep { get; set; } = default!;
        public DepartmentView DepartmentView { get; set; } = default!;
    }
}