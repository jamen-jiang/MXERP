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
        public Store? Store { get; set; }
        public Company? Company { get; set; }
        public SalesSpu? SalesSpuR { get; set; }
        public CustomerSpu? CustomerSpuR { get; set; }
        public Brand? BrandR { get; set; }
        public Spu? SpuR { get; set; }
        public Supplier? SupplierR { get; set; }
        public Warehouse? WarehouseR { get; set; }
        public SalesSpu? SalesSpuL { get; set; }
        public CustomerSpu? CustomerSpuL { get; set; }
        public Brand? BrandL { get; set; }
        public Spu? SpuL { get; set; }
        public Supplier? SupplierL { get; set; }
        public Warehouse? WarehouseL { get; set; }
    }
}
