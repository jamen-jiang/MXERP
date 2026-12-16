using MXERP.Domain.Companies;
using MXERP.Domain.Stores;

namespace MXERP.Application.Summarys
{
    /// <summary>
    /// 门店视图: 门店 + 公司
    /// </summary>
    public class StoreSummary
    {
        /// <summary>
        /// 门店
        /// </summary>
        public Store Store { get; set; } = default!;

        /// <summary>
        /// 公司
        /// </summary>
        public Company? Company { get; set; }
    }
}
