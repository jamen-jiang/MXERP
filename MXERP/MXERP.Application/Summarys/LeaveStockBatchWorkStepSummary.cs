namespace MXERP.Application.Summarys
{
    public class LeaveStockBatchWorkStepSummary
    {
        /// <summary>
        /// 出库批次工序
        /// </summary>
        public LeaveStockBatchWorkStep LeaveStockBatchWorkStep { get; set; } = default!;
        /// <summary>
        /// 工序
        /// </summary>
        public WorkStep WorkStep { get; set; } = default!;
    }
}
