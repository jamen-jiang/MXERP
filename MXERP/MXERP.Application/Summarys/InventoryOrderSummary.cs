namespace MXERP.Application.Summarys
{
    public class InventoryOrderSummary
    {
        public InventoryOrder InventoryOrder { get; set; } = default!;
        public IEnumerable<InventoryOrderItemSummary> InventoryOrderItemSummarys { get; set; } = [];
        public IEnumerable<AuditLog> AuditLogs { get; set; } = [];

        /// <summary>
        /// 产品列表
        /// </summary>
        public string SkuItems { get; set; } = string.Empty;
    }
}