namespace MXERP.Application.Summarys
{
    public class EnterStockOrderSummary
    {
        /// <summary>
        /// 入库单
        /// </summary>
        public EnterStockOrder EnterStockOrder { get; set; } = default!;
        /// <summary>
        /// 入库单明细汇总列表
        /// </summary>
        public IEnumerable<EnterStockOrderItemSummary> EnterStockOrderItemSummarys { get; set; } = [];
        /// <summary>
        /// 审核日志
        /// </summary>
        public IEnumerable<AuditLog> AuditLogs { get; set; } = [];

        /// <summary>
        /// 产品列表
        /// </summary>
        public string SkuItems { get; set; } = string.Empty;
    }
}