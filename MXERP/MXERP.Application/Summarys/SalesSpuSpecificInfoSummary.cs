namespace MXERP.Application.Summarys
{
    public class SalesSpuSpecificInfoSummary
    {
        public SalesSpu SalesSpu { get; set; } = default!;
        public SalesSpuAssignItem SalesSpuAssignItem { get; set; } = default!;
        public CompanySummary CompanySummary { get; set; } = default!;
        public SpuSummary SpuSummary { get; set; } = default!;
        public Warehouse Warehouse { get; set; } = default!;
        public IEnumerable<SalesSpuWorkStepSummary> SalesSpuWorkStepSummarys { get; set; } = [];
    }
}
