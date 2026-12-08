namespace MXERP.Application.Views
{
    public class OrderEventView
    {
        public OrderEvent OrderEvent { get; set; } = default!;
        public IEnumerable<Department> Departments { get; set; } = [];
        public IEnumerable<OrderEventItemView> OrderEventItemViews { get; set; } = [];
    }
}