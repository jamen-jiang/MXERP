namespace MXERP.Application.Views
{
    public class EmployeeView
    {
        /// <summary>
        /// 员工
        /// </summary>
        public Employee Employee { get; set; } = default!;

        /// <summary>
        /// 部门视图: 部门被删或不存在时为空
        /// </summary>
        public DepartmentView? DepartmentView { get; set; }
    }
}
