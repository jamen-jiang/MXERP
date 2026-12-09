namespace MXERP.Application.Views
{
    public class OrderEventItemView
    {
        public OrderEventItem OrderEventItem { get; set; } = default!;
        public List<CompanyView> Companies { get; set; } = [];
    }
}