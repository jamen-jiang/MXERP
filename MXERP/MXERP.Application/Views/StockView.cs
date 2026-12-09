namespace MXERP.Application.Views
{
    public class StockView : SkuInfoView
    {
        public string DegreesType { get; set; } = string.Empty;
        public Stock Stock { get; set; } = default!;
        public string? SpuCode { get; set; }
        public string? WarehouseCode { get; set; }
    }
}