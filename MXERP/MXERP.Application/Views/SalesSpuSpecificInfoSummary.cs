namespace MXERP.Application.Views
{
    public class SalesSpuSpecificInfoSummary
    {
        public SalesSpu SalesSpu { get; set; } = default!;
        public SalesSpuAssignItem SalesSpuAssignItem { get; set; } = default!;
        public CompanySummary? CompanySummary { get; set; }
        public SpuSummary? SpuSummary { get; set; }
        public Warehouse? Warehouse { get; set; }
        public IEnumerable<SalesSpuWorkStepSummary> SalesSpuWorkStepSummarys { get; set; } = [];
    }
}