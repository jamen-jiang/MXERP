namespace MXERP.Application.Views
{
    public class OrderEventSummary
    {
        public OrderEvent OrderEvent { get; set; } = default!;
        public List<DepartmentSummary> Departments { get; set; } = [];
        public List<OrderEventItemSummary> OrderEventItemSummarys { get; set; } = [];
    }
}