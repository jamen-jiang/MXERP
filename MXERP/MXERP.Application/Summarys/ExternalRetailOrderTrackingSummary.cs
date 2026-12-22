namespace MXERP.Application.Summarys
{
    public class ExternalRetailOrderTrackingSummary
    {
        /// <summary>
        /// 外部零售订单跟踪
        /// </summary>
        public ExternalRetailOrderTracking ExternalRetailOrderTracking { get; set; } = default!;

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
