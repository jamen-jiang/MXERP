namespace MXERP.Application.Summarys
{
    /// <summary>
    /// 销售预估查询视图
    /// </summary>
    public class SalesForecastSummary
    {
        /// <summary>
        /// 销售预测
        /// </summary>
        public SalesForecast SalesForecast { get; set; } = default!;
        /// <summary>
        /// 客户组
        /// </summary>
        public CustomerGroup? CustomerGroup { get; set; }
        /// <summary>
        /// 部门
        /// </summary>
        public Department? Department { get; set; }
        /// <summary>
        /// 销售预测明细汇总列表
        /// </summary>
        public IEnumerable<SalesForecastItemSummary> SalesForecastItemSummarys { get; set; } = [];
    }
}
