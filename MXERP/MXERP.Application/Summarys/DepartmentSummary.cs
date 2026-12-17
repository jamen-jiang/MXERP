namespace MXERP.Application.Summarys
{
    public class DepartmentSummary
    {
        /// <summary>
        /// 部门
        /// </summary>
        public Department Department { get; set; } = default!;

        /// <summary>
        /// 公司: 公司被删或不存在时为空
        /// </summary>
        public Company Company { get; set; } = default!;

        /// <summary>
        /// 父级部门代码
        /// </summary>
        public string? ParentCode { get; set; }

        /// <summary>
        /// 父级部门名称
        /// </summary>
        public string? ParentName { get; set; }

        /// <summary>
        /// 全称
        /// </summary>
        public string AllName
        {
            get
            {
                return ParentName.IsNullOrWhiteSpace()
                    ? Department.Name
                    : ParentName + "-" + Department.Name;
            }
        }
    }
}
