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
        /// <summary>
        /// 产品代码
        /// </summary>
        public string? SpuCode { get; set; }
        /// <summary>
        /// 仓库代码
        /// </summary>
        public string? WarehouseCode { get; set; }
    }
}