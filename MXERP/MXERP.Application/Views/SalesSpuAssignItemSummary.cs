namespace MXERP.Application.Views
{
    public class SalesSpuAssignItemSummary
    {
        public SalesSpuAssignItem SalesSpuAssignItem { get; set; } = default!;
        public SpuSummary? SpuSummary { get; set; }
        public Warehouse? Warehouse { get; set; }
    }
}