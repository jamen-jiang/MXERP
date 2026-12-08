namespace MXERP.Application.Views
{
    public class OrderEventItemView
    {
        public OrderEventItem OrderEventItem { get; set; } = default!;
        public IEnumerable<Company> Companies { get; set; } = [];
    }
}