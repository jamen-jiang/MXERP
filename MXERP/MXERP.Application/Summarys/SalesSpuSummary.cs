namespace MXERP.Application.Summarys
{
    public class SalesSpuSummary
    {
        public SalesSpu SalesSpu { get; set; } = default!;
        public CompanySummary CompanySummary { get; set; } = default!;
        public IEnumerable<long> AttachmentIds { get; set; } = [];
        public IEnumerable<long> MarkingAttachmentIds { get; set; } = [];
        public IEnumerable<SalesSpuAssignItemSummary> SalesSpuAssignItemSummarys { get; set; } = [];
        public IEnumerable<SalesSpuWorkStepSummary> SalesSpuWorkStepSummarys { get; set; } = [];
    }
}
