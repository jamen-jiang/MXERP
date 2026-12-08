namespace MXERP.Application.Views
{
    public class SalesSpuView
    {
        public SalesSpu SalesSpu { get; set; } = default!;
        public CompanyView CompanyView { get; set; } = default!;
        public IEnumerable<long>? AttachmentIds { get; set; }
        public IEnumerable<long>? MarkingAttachmentIds { get; set; }
        public IEnumerable<SalesSpuAssignItemView> SalesSpuAssignItemViews { get; set; } = [];
        public IEnumerable<SalesSpuWorkStepView> SalesSpuWorkStepViews { get; set; } = [];
    }
}