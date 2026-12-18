namespace MXERP.Application.Summarys
{
    public class SalesSpuOtherAssignItemSummary
    {
        /// <summary>
        /// 销售产品其他分配项
        /// </summary>
        public SalesSpuOtherAssignItem SalesSpuOtherAssignItem { get; set; } = default!;
        /// <summary>
        /// 销售产品
        /// </summary>
        public SalesSpu SalesSpu { get; set; } = default!;
        /// <summary>
        /// 客户分组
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
