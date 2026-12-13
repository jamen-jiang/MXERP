namespace MXERP.Application.Views
{
    public class SalesSpuSummary
    {
        public SalesSpu SalesSpu { get; set; } = default!;
        public CompanySummary? CompanySummary { get; set; }
        public IEnumerable<long>? AttachmentIds { get; set; }
        public IEnumerable<long>? MarkingAttachmentIds { get; set; }
        public IEnumerable<SalesSpuAssignItemSummary> SalesSpuAssignItemViews { get; set; } = [];
        public IEnumerable<SalesSpuWorkStepSummary> SalesSpuWorkStepViews { get; set; } = [];
    }
}