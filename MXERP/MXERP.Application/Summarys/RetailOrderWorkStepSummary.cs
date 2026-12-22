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
        public RetailOrderWorkStep PrevWorkStep { get; set; } = default!;

        /// <summary>
        /// 下一步工序
        /// </summary>
        public RetailOrderWorkStep NextWorkStep { get; set; } = default!;

        /// <summary>
        /// 部门汇总
        /// </summary>
        public Department Department { get; set; } = default!;
    }
}
