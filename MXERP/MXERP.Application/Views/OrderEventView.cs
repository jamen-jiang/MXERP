namespace MXERP.Application.Views
{
    public class OrderEventView
    {
        public OrderEvent OrderEvent { get; set; } = default!;
        public List<DepartmentView> Departments { get; set; } = [];
        public List<OrderEventItemView> OrderEventItemViews { get; set; } = [];
    }
}