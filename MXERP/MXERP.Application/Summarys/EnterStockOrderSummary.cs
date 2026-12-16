namespace MXERP.Application.Summarys
{
    public class EnterStockOrderSummary
    {
        public EnterStockOrder EnterStockOrder { get; set; } = default!;
        public IEnumerable<EnterStockOrderItemSummary> EnterStockOrderItemSummarys { get; set; } = [];
        public IEnumerable<AuditLog> AuditLogs { get; set; } = [];

        /// <summary>
        /// 产品列表
        /// </summary>
        public string SkuItems { get; set; } = string.Empty;
    }
}