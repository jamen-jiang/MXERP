namespace MXERP.Application.Summarys
{
    public class StockSummary : SkuInfoSummary
    {
        /// <summary>
        /// 度数类型
        /// </summary>
        public string DegreesType { get; set; } = string.Empty;

        /// <summary>
        /// 库存
        /// </summary>
        public Stock Stock { get; set; } = default!;
    }
}
