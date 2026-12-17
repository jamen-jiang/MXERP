namespace MXERP.Application.Summarys
{
    public class SalesSpuWorkStepSummary
    {
        /// <summary>
        /// 销售产品工序
        /// </summary>
        public SalesSpuWorkStep SalesSpuWorkStep { get; set; } = default!;

        /// <summary>
        /// 工序
        /// </summary>
        public WorkStep WorkStep { get; set; } = default!;
    }
}
