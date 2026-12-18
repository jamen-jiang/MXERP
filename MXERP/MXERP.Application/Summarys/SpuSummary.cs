namespace MXERP.Application.Summarys
{
    public class SpuSummary
    {
        /// <summary>
        /// 产品
        /// </summary>
        public Spu Spu { get; set; } = default!;

        /// <summary>
        /// 供应商
        /// </summary>
        public Supplier Supplier { get; set; } = default!;

        /// <summary>
        /// 产品品牌
        /// </summary>
        public SpuBrand SpuBrand { get; set; } = default!;

        /// <summary>
        /// 币种
        /// </summary>
        public Currency Currency { get; set; } = default!;

        /// <summary>
        /// 单位
        /// </summary>
        public Unit Unit { get; set; } = default!;

        /// <summary>
        /// 税率
        /// </summary>
        public TaxRate TaxRate { get; set; } = default!;

        /// <summary>
        /// 附件Id列表
        /// </summary>
        public IEnumerable<long> AttachmentIds { get; set; } = [];

        /// <summary>
        /// 公司列表
        /// </summary>
        public IEnumerable<Company> Companies { get; set; } = [];
    }
}
