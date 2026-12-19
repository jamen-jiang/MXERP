namespace MXERP.Application.Summarys
{
    public class RetailOrderSummary
    {
        /// <summary>
        /// 零售订单
        /// </summary>
        public RetailOrder RetailOrder { get; set; } = default!;

        /// <summary>
        /// 门店
        /// </summary>
        public Store Store { get; set; } = default!;

        /// <summary>
        /// 客户分组
        /// </summary>
        public CustomerGroup CustomerGroup { get; set; } = default!;

        /// <summary>
        /// 零售订单明细视图(右)
        /// </summary>
        public RetailOrderItemSummary RetailOrderItemSummaryR { get; set; } = default!;

        /// <summary>
        /// 零售订单明细视图(左)
        /// </summary>
        public RetailOrderItemSummary RetailOrderItemSummaryL { get; set; } = default!;

        /// <summary>
        /// 零售订单跟踪汇总列表
        /// </summary>
        public IEnumerable<RetailOrderTrackingMainSummary> RetailOrderTrackingSummarys { get; set; } =
        [];

        /// <summary>
        /// 审核日志
        /// </summary>
        public IEnumerable<AuditLog> AuditLogs { get; set; } = [];
    }
}
