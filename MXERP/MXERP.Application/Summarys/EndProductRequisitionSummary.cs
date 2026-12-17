namespace MXERP.Application.Summarys
{
    /// <summary>
    /// 成品备货申请查询视图
    /// </summary>
    public class EndProductRequisitionSummary
    {
        /// <summary>
        /// 成品备货申请
        /// </summary>
        public EndProductRequisition EndProductRequisition { get; set; } = default!;
        /// <summary>
        /// 门店
        /// </summary>
        public Store? Store { get; set; }
        /// <summary>
        /// 申请部门
        /// </summary>
        public Department? Department { get; set; }
        /// <summary>
        /// 成品备货申请明细汇总列表
        /// </summary>
        public IEnumerable<EndProductRequisitionItemSummary> EndProductRequisitionItemSummarys { get; set; } = [];
    }
}
