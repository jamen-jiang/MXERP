namespace MXERP.Application.Views
{
    public class DepartmentView
    {
        /// <summary>
        /// 部门
        /// </summary>
        public Department Department { get; set; } = default!;

        /// <summary>
        /// 公司
        /// </summary>
        public Company Company { get; set; } = default!;

        /// <summary>
        /// 父级名称
        /// </summary>
        public string? ParentName { get; set; }

        /// <summary>
        /// 全称
        /// </summary>
        public string AllName
        {
            get { return ParentName.IsNullOrWhiteSpace() ? Department.Name : ParentName + "-" + Department.Name; }
        }
    }
}