namespace MXERP.Application.Summarys
{
    public class SalesSpuSpecificInfoSummary
    {
        /// <summary>
        /// 销售产品
        /// </summary>
        public SalesSpu SalesSpu { get; set; } = default!;
        /// <summary>
        /// 销售产品分配项
        /// </summary>
        public SalesSpuAssignItem SalesSpuAssignItem { get; set; } = default!;
        /// <summary>
        /// 客户分组
        /// </summary>
        public CustomerGroup CustomerGroup { get; set; } = default!;
        /// <summary>
        /// 产品汇总
        /// </summary>
        public SpuSummary SpuSummary { get; set; } = default!;
        /// <summary>
        /// 仓库
        /// </summary>
        public Warehouse Warehouse { get; set; } = default!;
        /// <summary>
        /// 销售产品工序汇总列表
        /// </summary>
        public IEnumerable<SalesSpuWorkStepSummary> SalesSpuWorkStepSummarys { get; set; } = [];
    }
}
