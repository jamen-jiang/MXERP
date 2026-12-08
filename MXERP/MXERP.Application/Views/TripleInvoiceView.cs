namespace MXERP.Application.Views
{
    public class TripleInvoiceView
    {
        public TripleInvoice TripleInvoice { get; set; } = default!;
        public Store Store { get; set; } = default!;
        public Company Company { get; set; } = default!;
        public SalesSpu SalesSpuR { get; set; } = default!;
        public CustomerSpu CustomerSpuR { get; set; } = default!;
        public Brand BrandR { get; set; } = default!;
        public Spu SpuR { get; set; } = default!;
        public Supplier SupplierR { get; set; } = default!;
        public Warehouse WarehouseR { get; set; } = default!;
        public SalesSpu SalesSpuL { get; set; } = default!;
        public CustomerSpu CustomerSpuL { get; set; } = default!;
        public Brand BrandL { get; set; } = default!;
        public Spu SpuL { get; set; } = default!;
        public Supplier SupplierL { get; set; } = default!;
        public Warehouse WarehouseL { get; set; } = default!;
    }
}