namespace MXERP.Application.Summarys
{
    public class SkuInfoSummary
    {
        /// <summary>
        /// 规格汇总
        /// </summary>
        public SkuSummary SkuSummary { get; set; } = default!;
        /// <summary>
        /// 仓库
        /// </summary>
        public Warehouse Warehouse { get; set; } = default!;
    }
}