namespace MXERP.Application.Summarys
{
    public class SalesSpuAssignItemSummary
    {
        /// <summary>
        /// 销售产品分配项
        /// </summary>
        public SalesSpuAssignItem SalesSpuAssignItem { get; set; } = default!;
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
