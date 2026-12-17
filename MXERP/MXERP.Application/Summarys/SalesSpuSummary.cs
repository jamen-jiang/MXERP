namespace MXERP.Application.Summarys
{
    public class SalesSpuSummary
    {
        /// <summary>
        /// 销售产品
        /// </summary>
        public SalesSpu SalesSpu { get; set; } = default!;
        /// <summary>
        /// 公司汇总
        /// </summary>
        public CompanySummary CompanySummary { get; set; } = default!;
        /// <summary>
        /// 附件Id列表
        /// </summary>
        public IEnumerable<long> AttachmentIds { get; set; } = [];
        /// <summary>
        /// 唛头附件Id列表
        /// </summary>
        public IEnumerable<long> MarkingAttachmentIds { get; set; } = [];
        /// <summary>
        /// 销售产品分配项汇总列表
        /// </summary>
        public IEnumerable<SalesSpuAssignItemSummary> SalesSpuAssignItemSummarys { get; set; } = [];
        /// <summary>
        /// 销售产品工序汇总列表
        /// </summary>
        public IEnumerable<SalesSpuWorkStepSummary> SalesSpuWorkStepSummarys { get; set; } = [];
    }
}
