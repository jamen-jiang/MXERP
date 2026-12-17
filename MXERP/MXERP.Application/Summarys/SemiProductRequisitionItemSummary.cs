namespace MXERP.Application.Summarys
{
    /// <summary>
    /// 半成品备货申请明细行查询视图
    /// </summary>
    public class SemiProductRequisitionItemSummary
    {
        public SemiProductRequisitionItem SemiProductRequisitionItem { get; set; } = default!;
        public IEnumerable<SemiProductRequisitionItemSkuSummary> SemiProductRequisitionItemSkuSummarys { get; set; } = [];
    }
}
