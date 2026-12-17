namespace MXERP.Application.Summarys
{
    /// <summary>
    /// 半成品备货申请查询视图
    /// </summary>
    public class SemiProductRequisitionSummary
    {
        public SemiProductRequisition SemiProductRequisition { get; set; } = default!;
        public Store? Store { get; set; }
        public Department? Department { get; set; }
        public SalesForecast? SalesForecast { get; set; }
        public IEnumerable<SemiProductRequisitionItemSummary> SemiProductRequisitionItemSummarys { get; set; } = [];
    }
}
