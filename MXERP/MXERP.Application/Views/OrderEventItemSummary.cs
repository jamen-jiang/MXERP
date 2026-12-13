namespace MXERP.Application.Views
{
    public class OrderEventItemSummary
    {
        public OrderEventItem OrderEventItem { get; set; } = default!;
        public List<CompanySummary> Companies { get; set; } = [];
    }
}