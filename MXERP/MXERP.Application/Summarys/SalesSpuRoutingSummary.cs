using MXERP.Domain.Routings;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Spus;

namespace MXERP.Application.Summarys
{
    public class SalesSpuRoutingSummary
    {
        /// <summary>
        /// 销售产品工艺路线
        /// </summary>
        public SalesSpuRouting SalesSpuRouting { get; set; } = default!;
        /// <summary>
        /// 产品
        /// </summary>
        public Spu? Spu { get; set; }
        /// <summary>
        /// 工艺路线
        /// </summary>
        public Routing? Routing { get; set; }
    }
}
