namespace MXERP.Application.Views
{
    public class SalesSpuSpecificInfoView
    {
        public SalesSpu SalesSpu { get; set; } = default!;
        public SalesSpuAssignItem SalesSpuAssignItem { get; set; } = default!;
        public CompanyView CompanyView { get; set; } = default!;
        public SpuView SpuView { get; set; } = default!;
        public Warehouse Warehouse { get; set; } = default!;
        public IEnumerable<SalesSpuWorkStepView> SalesSpuWorkStepViews { get; set; } = [];
    }
}