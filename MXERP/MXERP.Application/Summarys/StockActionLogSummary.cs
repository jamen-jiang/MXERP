namespace MXERP.Application.Summarys
{
    public class StockActionLogSummary : SkuInfoSummary
    {
        /// <summary>
        /// 库存操作日志视图
        /// </summary>
        public StockActionLogView StockActionLogView { get; set; } = default!;
        /// <summary>
        /// 门店
        /// </summary>
        public Store Store { get; set; } = default!;
        /// <summary>
        /// 公司
        /// </summary>
        public Company Company { get; set; } = default!;
    }
}