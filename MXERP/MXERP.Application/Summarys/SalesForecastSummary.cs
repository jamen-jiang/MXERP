namespace MXERP.Application.Summarys
{
    /// <summary>
    /// 销售预估查询视图
    /// </summary>
    public class SalesForecastSummary
    {
        public SalesForecast SalesForecast { get; set; } = default!;
        public Store? Store { get; set; }
        public Department? Department { get; set; }
        public IEnumerable<SalesForecastItemSummary> SalesForecastItemSummarys { get; set; } = [];
    }
}
