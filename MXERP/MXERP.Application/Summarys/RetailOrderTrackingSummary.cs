namespace MXERP.Application.Summarys
{
    public class RetailOrderTrackingSummary
    {
        /// <summary>
        /// 零售订单跟踪
        /// </summary>
        public RetailOrderTracking RetailOrderTracking { get; set; } = default!;
        /// <summary>
        /// 零售订单汇总
        /// </summary>
        public RetailOrderSummary RetailOrderSummary { get; set; } = default!;
        /// <summary>
        /// 零售订单工序
        /// </summary>
        public RetailOrderWorkStep RetailOrderWorkStep { get; set; } = default!;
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

    public class RetailOrderTrackingMainSummary
    {
        /// <summary>
        /// 零售订单跟踪
        /// </summary>
        public RetailOrderTracking RetailOrderTracking { get; set; } = default!;
        /// <summary>
        /// 零售订单工序
        /// </summary>
        public RetailOrderWorkStep RetailOrderWorkStep { get; set; } = default!;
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