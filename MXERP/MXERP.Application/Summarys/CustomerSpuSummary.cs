namespace MXERP.Application.Summarys
{
    public class CustomerSpuSummary
    {
        /// <summary>
        /// 客人产品
        /// </summary>
        public CustomerSpu CustomerSpu { get; set; } = default!;

        /// <summary>
        /// 销售产品
        /// </summary>
        public SalesSpu SalesSpu { get; set; } = default!;

        /// <summary>
        /// 客户分组
        /// </summary>
        public CustomerGroup CustomerGroup { get; set; } = default!;

        /// <summary>
        /// 品牌
        /// </summary>
        public Brand Brand { get; set; } = default!;

        /// <summary>
        /// 附件Id列表
        /// </summary>
        public IEnumerable<long>? AttachmentIds { get; set; }
    }
}
