namespace MXERP.Application.Views
{
    public class StoreView
    {
        public Store Store { get; set; } = default!;
        public Company Company { get; set; } = default!;
        public IEnumerable<StoreContactView> StoreContactViews { get; set; } = [];
    }
}