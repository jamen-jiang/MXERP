namespace MXERP.Application.Summarys
{
    public class SpuStockSummary
    {
        /// <summary>
        /// 产品库存视图
        /// </summary>
        public SpuStockView SpuStockView { get; set; } = default!;
        /// <summary>
        /// 产品汇总
        /// </summary>
        public SpuSummary SpuSummary { get; set; } = default!;
        /// <summary>
        /// 仓库
        /// </summary>
        public Warehouse Warehouse { get; set; } = default!;
    }
}