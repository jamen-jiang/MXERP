namespace MXERP.Application.Summarys
{
    public class RetailOrderWorkStepSummary
    {
        /// <summary>
        /// 工序
        /// </summary>
        public RetailOrderWorkStep WorkStep { get; set; } = default!;
        /// <summary>
        /// 上一步工序
        /// </summary>
        public RetailOrderWorkStep? PrevWorkStep { get; set; }
        /// <summary>
        /// 下一步工序
        /// </summary>
        public RetailOrderWorkStep? NextWorkStep { get; set; }
        /// <summary>
        /// 部门汇总
        /// </summary>
        public DepartmentSummary? DepartmentSummary { get; set; }
    }
}
