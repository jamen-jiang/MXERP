namespace MXERP.Application.Views
{
    public class EnterStockOrderView
    {
        public EnterStockOrder EnterStockOrder { get; set; } = default!;
        public IEnumerable<EnterStockOrderItemView> EnterStockOrderItemViews { get; set; } = [];
        public IEnumerable<AuditLog> AuditLogs { get; set; } = [];

        /// <summary>
        /// 产品列表
        /// </summary>
        public string SkuItems { get; set; } = string.Empty;
    }
}