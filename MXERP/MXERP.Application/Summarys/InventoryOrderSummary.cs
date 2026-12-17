namespace MXERP.Application.Summarys
{
    public class InventoryOrderSummary
    {
        /// <summary>
        /// 库存订单
        /// </summary>
        public InventoryOrder InventoryOrder { get; set; } = default!;
        /// <summary>
        /// 库存订单明细汇总列表
        /// </summary>
        public IEnumerable<InventoryOrderItemSummary> InventoryOrderItemSummarys { get; set; } = [];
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