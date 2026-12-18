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
        /// 客户组
        /// </summary>
        public CustomerGroup CustomerGroup { get; set; } = default!;
    }
}
