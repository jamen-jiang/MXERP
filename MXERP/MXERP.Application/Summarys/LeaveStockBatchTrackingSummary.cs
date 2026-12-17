namespace MXERP.Application.Summarys
{
    public class LeaveStockBatchTrackingSummary
    {
        /// <summary>
        /// 出库批次跟踪
        /// </summary>
        public LeaveStockBatchTracking LeaveStockBatchTracking { get; set; } = default!;
        /// <summary>
        /// 工序
        /// </summary>
        public WorkStep WorkStep { get; set; } = default!;
        /// <summary>
        /// 员工
        /// </summary>
        public Employee Employee { get; set; } = default!;
        /// <summary>
        /// 出库部门
        /// </summary>
        public Department OutDepartment { get; set; } = default!;
        /// <summary>
        /// 入库部门
        /// </summary>
        public Department InDepartment { get; set; } = default!;
    }
}
