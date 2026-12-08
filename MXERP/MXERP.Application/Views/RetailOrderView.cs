namespace MXERP.Application.Views
{
    public class RetailOrderView
    {
        public RetailOrder RetailOrder { get; set; } = default!;
        public Store Store { get; set; } = default!;
        public Company Company { get; set; } = default!;
        public RetailOrderItemView RetailOrderItemViewR { get; set; } = default!;
        public RetailOrderItemView RetailOrderItemViewL { get; set; } = default!;
        public IEnumerable<RetailOrderTrackingMainView> RetailOrderTrackingViews { get; set; } = [];
        public IEnumerable<AuditLog> AuditLogs { get; set; } = [];
    }
}