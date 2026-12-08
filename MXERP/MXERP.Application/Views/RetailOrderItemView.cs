namespace MXERP.Application.Views
{
    public class RetailOrderItemView
    {
        public RetailOrderItem RetailOrderItem { get; set; } = default!;
        public SalesSpu SalesSpu { get; set; } = default!;
        public CustomerSpu CustomerSpu { get; set; } = default!;
        public Brand Brand { get; set; } = default!;
        public SpuView SpuView { get; set; } = default!;
        public Warehouse Warehouse { get; set; } = default!;
    }
}