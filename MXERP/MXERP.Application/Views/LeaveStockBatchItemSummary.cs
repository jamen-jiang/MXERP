namespace MXERP.Application.Views
{
    public class LeaveStockBatchItemSummary : SkuInfoSummary
    {
        public LeaveStockBatchItem LeaveStockBatchItem { get; set; } = default!;
        public SalesSpu SalesSpu { get; set; } = default!;
        public CustomerSpu CustomerSpu { get; set; } = default!;
        public Brand Brand { get; set; } = default!;
        public Spu Spu { get; set; } = default!;
        public Supplier Supplier { get; set; } = default!;
    }
}
