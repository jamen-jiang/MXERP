namespace MXERP.Application.Summarys
{
    public class LeaveStockBatchSummary
    {
        /// <summary>
        /// 出库批次
        /// </summary>
        public LeaveStockBatch LeaveStockBatch { get; set; } = default!;
        /// <summary>
        /// 部门
        /// </summary>
        public Department Department { get; set; } = default!;
        /// <summary>
        /// 门店
        /// </summary>
        public Store Store { get; set; } = default!;
        /// <summary>
        /// 公司
        /// </summary>
        public Company Company { get; set; } = default!;
        /// <summary>
        /// 客户组
        /// </summary>
        public CustomerGroup CustomerGroup { get; set; } = default!;
        /// <summary>
        /// 出库批次产品汇总列表
        /// </summary>
        public IEnumerable<LeaveStockBatchSpuSummary> LeaveStockBatchSpuSummarys { get; set; } = [];
        /// <summary>
        /// 出库批次明细汇总列表
        /// </summary>
        public IEnumerable<LeaveStockBatchItemSummary> LeaveStockBatchItemSummarys { get; set; } =
        [];
        /// <summary>
        /// 出库批次工序汇总列表
        /// </summary>
        public IEnumerable<LeaveStockBatchWorkStepSummary> LeaveStockBatchWorkStepSummarys { get; set; } =
        [];
        /// <summary>
        /// 出库批次跟踪汇总列表
        /// </summary>
        public IEnumerable<LeaveStockBatchTrackingSummary> LeaveStockBatchTrackingSummarys { get; set; } =
        [];
        /// <summary>
        /// 审核日志
        /// </summary>
        public IEnumerable<AuditLog> AuditLogs { get; set; } = [];
    }
}
