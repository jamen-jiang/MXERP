namespace MXERP.Application.Summarys
{
    public class SalesSpuOtherAssignItemSummary
    {
        public SalesSpuOtherAssignItem SalesSpuOtherAssignItem { get; set; } = default!;
        public SalesSpu SalesSpu { get; set; } = default!;
        public Company Company { get; set; } = default!;
        public Spu Spu { get; set; } = default!;
        public Supplier Supplier { get; set; } = default!;
        public Warehouse Warehouse { get; set; } = default!;
    }
}
