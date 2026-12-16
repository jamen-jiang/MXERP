using MXERP.Domain.Routings;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Spus;

namespace MXERP.Application.Summarys
{
    public class SalesSpuRoutingSummary
    {
        public SalesSpuRouting SalesSpuRouting { get; set; } = default!;
        public Spu? Spu { get; set; }
        public Routing? Routing { get; set; }
    }
}
