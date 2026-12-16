namespace MXERP.Application.Summarys
{
    public class EmployeeSummary
    {
        /// <summary>
        /// 员工
        /// </summary>
        public Employee Employee { get; set; } = default!;

        /// <summary>
        /// 部门视图: 部门被删或不存在时为空
        /// </summary>
        public DepartmentSummary? DepartmentSummary { get; set; }
    }
}
