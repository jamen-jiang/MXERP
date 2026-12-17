namespace MXERP.Application.Summarys
{
    /// <summary>
    /// 半成品备货申请规格行查询视图
    /// </summary>
    public class SemiProductRequisitionItemSkuSummary
    {
        /// <summary>
        /// 半成品备货申请规格行
        /// </summary>
        public SemiProductRequisitionItemSku SemiProductRequisitionItemSku { get; set; } = default!;
        /// <summary>
        /// 供应商
        /// </summary>
        public Supplier? Supplier { get; set; }
    }
}
