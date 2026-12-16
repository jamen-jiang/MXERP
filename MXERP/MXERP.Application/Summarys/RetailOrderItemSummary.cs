namespace MXERP.Application.Summarys
{
    public class RetailOrderItemSummary
    {
        public RetailOrderItem RetailOrderItem { get; set; } = default!;
        public SalesSpu SalesSpu { get; set; } = default!;
        public CustomerSpu CustomerSpu { get; set; } = default!;
        public Brand Brand { get; set; } = default!;
        public SpuSummary SpuSummary { get; set; } = default!;
        public Warehouse Warehouse { get; set; } = default!;
    }
}