namespace MXERP.Application.Views
{
    public class LeaveStockBatchItemView : SkuInfoView
    {
        public LeaveStockBatchItem LeaveStockBatchItem { get; set; } = default!;
        public SalesSpu SalesSpu { get; set; } = default!;
        public CustomerSpu CustomerSpu { get; set; } = default!;
        public Brand Brand { get; set; } = default!;
    }
}