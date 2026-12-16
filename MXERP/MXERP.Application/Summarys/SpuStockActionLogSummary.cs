namespace MXERP.Application.Summarys
{
    public class SpuStockActionLogSummary
    {
        public SpuStockActionLogView SpuStockActionLogView { get; set; } = default!;
        public Store Store { get; set; } = default!;
        public Company Company { get; set; } = default!;
        public Spu Spu { get; set; } = default!;
        public Supplier Supplier { get; set; } = default!;
        public Warehouse Warehouse { get; set; } = default!;
    }
}