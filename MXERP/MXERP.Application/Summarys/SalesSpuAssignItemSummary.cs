namespace MXERP.Application.Summarys
{
    public class SalesSpuAssignItemSummary
    {
        public SalesSpuAssignItem SalesSpuAssignItem { get; set; } = default!;
        public SpuSummary SpuSummary { get; set; } = default!;
        public Warehouse Warehouse { get; set; } = default!;
    }
}
