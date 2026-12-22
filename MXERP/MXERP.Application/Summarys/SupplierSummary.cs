using MXERP.Domain.Suppliers;
using MXERP.Domain.TaxRates;

namespace MXERP.Application.Summarys
{
    /// <summary>
    /// 供应商视图: 供应商 + 税率
    /// </summary>
    public class SupplierSummary
    {
        /// <summary>
        /// 供应商
        /// </summary>
        public Supplier Supplier { get; set; } = default!;

        /// <summary>
        /// 税率
        /// </summary>
        public TaxRate TaxRate { get; set; } = default!;
    }
}
