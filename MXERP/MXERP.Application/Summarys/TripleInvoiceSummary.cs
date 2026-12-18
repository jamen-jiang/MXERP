using MXERP.Domain.Brands;
using MXERP.Domain.CustomerGroups;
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
    /// 三联发票视图: 发票主表 + 门店/客户分组 + 右眼/左眼维表
    /// </summary>
    public class TripleInvoiceSummary
    {
        /// <summary>
        /// 三联发票
        /// </summary>
        public TripleInvoice TripleInvoice { get; set; } = default!;
        /// <summary>
        /// 门店
        /// </summary>
        public Store Store { get; set; } = default!;
        /// <summary>
        /// 客户分组
        /// </summary>
        public CustomerGroup CustomerGroup { get; set; } = default!;
        /// <summary>
        /// 销售产品(右)
        /// </summary>
        public SalesSpu SalesSpuR { get; set; } = default!;
        /// <summary>
        /// 客人产品(右)
        /// </summary>
        public CustomerSpu CustomerSpuR { get; set; } = default!;
        /// <summary>
        /// 品牌(右)
        /// </summary>
        public Brand BrandR { get; set; } = default!;
        /// <summary>
        /// 产品(右)
        /// </summary>
        public Spu SpuR { get; set; } = default!;
        /// <summary>
        /// 供应商(右)
        /// </summary>
        public Supplier SupplierR { get; set; } = default!;
        /// <summary>
        /// 仓库(右)
        /// </summary>
        public Warehouse WarehouseR { get; set; } = default!;
        /// <summary>
        /// 销售产品(左)
        /// </summary>
        public SalesSpu SalesSpuL { get; set; } = default!;
        /// <summary>
        /// 客人产品(左)
        /// </summary>
        public CustomerSpu CustomerSpuL { get; set; } = default!;
        /// <summary>
        /// 品牌(左)
        /// </summary>
        public Brand BrandL { get; set; } = default!;
        /// <summary>
        /// 产品(左)
        /// </summary>
        public Spu SpuL { get; set; } = default!;
        /// <summary>
        /// 供应商(左)
        /// </summary>
        public Supplier SupplierL { get; set; } = default!;
        /// <summary>
        /// 仓库(左)
        /// </summary>
        public Warehouse WarehouseL { get; set; } = default!;
    }
}
