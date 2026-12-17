namespace MXERP.Application.Summarys
{
    /// <summary>
    /// 半成品备货申请明细行查询视图
    /// </summary>
    public class SemiProductRequisitionItemSummary
    {
        /// <summary>
        /// 半成品备货申请明细行
        /// </summary>
        public SemiProductRequisitionItem SemiProductRequisitionItem { get; set; } = default!;
        /// <summary>
        /// 规格行查询视图列表
        /// </summary>
        public IEnumerable<SemiProductRequisitionItemSkuSummary> SemiProductRequisitionItemSkuSummarys { get; set; } = [];
    }
}
