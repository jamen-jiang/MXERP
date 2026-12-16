namespace MXERP.Application.Summarys
{
    public class PurchasePlanItemSummary : SkuInfoSummary
    {
        public PurchasePlanItem PurchasePlanItem { get; set; } = default!;
        public SalesSpu SalesSpu { get; set; } = default!;
        public CustomerSpu CustomerSpu { get; set; } = default!;
        public Brand Brand { get; set; } = default!;
    }
}