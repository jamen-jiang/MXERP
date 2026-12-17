namespace MXERP.Application.Summarys
{
    /// <summary>
    /// 半成品备货申请规格行查询视图
    /// </summary>
    public class SemiProductRequisitionItemSkuSummary
    {
        public SemiProductRequisitionItemSku SemiProductRequisitionItemSku { get; set; } = default!;
        public Supplier? Supplier { get; set; }
    }
}
