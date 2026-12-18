namespace MXERP.Application.Summarys
{
    public class SpuStockActionLogSummary
    {
        /// <summary>
        /// 产品库存操作日志视图
        /// </summary>
        public SpuStockActionLogView SpuStockActionLogView { get; set; } = default!;

        /// <summary>
        /// 门店
        /// </summary>
        public Store Store { get; set; } = default!;

        /// <summary>
        /// 客户组
        /// </summary>
        public CustomerGroup CustomerGroup { get; set; } = default!;

        /// <summary>
        /// 产品
        /// </summary>
        public Spu Spu { get; set; } = default!;

        /// <summary>
        /// 供应商
        /// </summary>
        public Supplier Supplier { get; set; } = default!;

        /// <summary>
        /// 仓库
        /// </summary>
        public Warehouse Warehouse { get; set; } = default!;
    }
}
