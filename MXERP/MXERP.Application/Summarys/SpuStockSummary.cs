namespace MXERP.Application.Summarys
{
    public class SpuStockSummary
    {
        public SpuStockView SpuStockView { get; set; } = default!;
        public SpuSummary SpuSummary { get; set; } = default!;
        public Warehouse Warehouse { get; set; } = default!;
    }
}