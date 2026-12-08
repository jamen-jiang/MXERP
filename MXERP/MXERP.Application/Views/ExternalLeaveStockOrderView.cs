namespace MXERP.Application.Views
{
    public class ExternalLeaveStockOrderView
    {
        public ExternalLeaveStockOrder ExternalLeaveStockOrder { get; set; } = default!;
        public Store Store { get; set; } = default!;
        public Company Company { get; set; } = default!;
        public SalesSpu SalesSpu { get; set; } = default!;
        public SpuView SpuView { get; set; } = default!;
        public IEnumerable<ExternalLeaveStockOrderTrackingView> ExternalLeaveStockOrderTrackingViews { get; set; } = [];
        public IEnumerable<AuditLog> AuditLogs { get; set; } = [];
    }
}