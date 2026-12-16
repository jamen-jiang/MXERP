namespace MXERP.Application.Summarys
{
    public class SalesSpuOtherAssignItemSummary
    {
        public SalesSpuOtherAssignItem SalesSpuOtherAssignItem { get; set; } = default!;
        public SalesSpu? SalesSpu { get; set; }
        public Company? Company { get; set; }
        public Spu? Spu { get; set; }
        public Supplier? Supplier { get; set; }
        public Warehouse? Warehouse { get; set; }
    }
}
