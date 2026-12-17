namespace MXERP.Application.Summarys
{
    /// <summary>
    /// 半成品备货申请查询视图
    /// </summary>
    public class SemiProductRequisitionSummary
    {
        /// <summary>
        /// 半成品备货申请
        /// </summary>
        public SemiProductRequisition SemiProductRequisition { get; set; } = default!;
        /// <summary>
        /// 门店
        /// </summary>
        public Store? Store { get; set; }
        /// <summary>
        /// 申请部门
        /// </summary>
        public Department? Department { get; set; }
        /// <summary>
        /// 销售预估
        /// </summary>
        public SalesForecast? SalesForecast { get; set; }
        /// <summary>
        /// 明细行查询视图列表
        /// </summary>
        public IEnumerable<SemiProductRequisitionItemSummary> SemiProductRequisitionItemSummarys { get; set; } = [];
    }
}
