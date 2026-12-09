namespace MXERP.Application.Views
{
    public class SalesSpuSpecificInfoView
    {
        public SalesSpu SalesSpu { get; set; } = default!;
        public SalesSpuAssignItem SalesSpuAssignItem { get; set; } = default!;
        public CompanyView? CompanyView { get; set; }
        public SpuView? SpuView { get; set; }
        public Warehouse? Warehouse { get; set; }
        public IEnumerable<SalesSpuWorkStepView> SalesSpuWorkStepViews { get; set; } = [];
    }
}