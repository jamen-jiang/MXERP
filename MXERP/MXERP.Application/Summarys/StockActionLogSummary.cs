namespace MXERP.Application.Summarys
{
    public class StockActionLogSummary : SkuInfoSummary
    {
        public StockActionLogView StockActionLogView { get; set; } = default!;
        public Store Store { get; set; } = default!;
        public Company Company { get; set; } = default!;
    }
}