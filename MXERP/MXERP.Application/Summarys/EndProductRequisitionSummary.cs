namespace MXERP.Application.Summarys
{
    /// <summary>
    /// 成品备货申请查询视图
    /// </summary>
    public class EndProductRequisitionSummary
    {
        public EndProductRequisition EndProductRequisition { get; set; } = default!;
        public Store? Store { get; set; }
        public IEnumerable<EndProductRequisitionItemSummary> EndProductRequisitionItemSummarys { get; set; } = [];
    }
}
