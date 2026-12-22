using MXERP.Domain.CustomerGroups;
using MXERP.Domain.Stores;

namespace MXERP.Application.Summarys
{
    /// <summary>
    /// 门店视图: 门店 + 客户分组
    /// </summary>
    public class StoreSummary
    {
        /// <summary>
        /// 门店
        /// </summary>
        public Store Store { get; set; } = default!;

        /// <summary>
        /// 客户分组
        /// </summary>
        public CustomerGroup CustomerGroup { get; set; } = default!;
    }
}
