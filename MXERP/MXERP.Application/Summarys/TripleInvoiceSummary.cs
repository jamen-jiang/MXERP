using MXERP.Domain.Brands;
using MXERP.Domain.Companies;
using MXERP.Domain.CustomersSpus;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Spus;
using MXERP.Domain.Stores;
using MXERP.Domain.Suppliers;
using MXERP.Domain.TripleInvoices;
using MXERP.Domain.Warehouses;

namespace MXERP.Application.Summarys
{
    /// <summary>
    /// 三联发票视图: 发票主表 + 门店/公司 + 右眼/左眼维表
    /// </summary>
    public class TripleInvoiceSummary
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
