namespace MXERP.Application.Views
{
    public class InventoryOrderView
    {
        public InventoryOrder InventoryOrder { get; set; } = default!;
        public IEnumerable<InventoryOrderItemView> InventoryOrderItemViews { get; set; } = [];
        public IEnumerable<AuditLog> AuditLogs { get; set; } = [];

        /// <summary>
        /// 产品列表
        /// </summary>
        public string SkuItems { get; set; } = string.Empty;
    }
}