namespace MXERP.Application.Summarys
{
    public class RetailOrderSummary
    {
        public RetailOrder RetailOrder { get; set; } = default!;
        public Store Store { get; set; } = default!;
        public Company Company { get; set; } = default!;
        public RetailOrderItemSummary RetailOrderItemViewR { get; set; } = default!;
        public RetailOrderItemSummary RetailOrderItemViewL { get; set; } = default!;
        public IEnumerable<RetailOrderTrackingMainSummary> RetailOrderTrackingSummarys { get; set; } = [];
        public IEnumerable<AuditLog> AuditLogs { get; set; } = [];
    }
}