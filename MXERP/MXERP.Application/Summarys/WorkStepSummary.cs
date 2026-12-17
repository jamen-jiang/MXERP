namespace MXERP.Application.Summarys
{
    public class WorkStepSummary
    {
        /// <summary>
        /// 工序
        /// </summary>
        public WorkStep WorkStep { get; set; } = default!;
        /// <summary>
        /// 上一步工序
        /// </summary>
        public WorkStep PrevWorkStep { get; set; } = default!;
        /// <summary>
        /// 下一步工序
        /// </summary>
        public WorkStep NextWorkStep { get; set; } = default!;
        /// <summary>
        /// 部门汇总
        /// </summary>
        public DepartmentSummary DepartmentSummary { get; set; } = default!;
    }
}
