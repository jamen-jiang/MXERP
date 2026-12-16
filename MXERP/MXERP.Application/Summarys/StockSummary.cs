namespace MXERP.Application.Summarys
{
    public class StockSummary : SkuInfoSummary
    {
        public string DegreesType { get; set; } = string.Empty;
        public Stock Stock { get; set; } = default!;
        public string? SpuCode { get; set; }
        public string? WarehouseCode { get; set; }
    }
}