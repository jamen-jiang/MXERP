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
        public SalesSpu? SalesSpu { get; set; }
        /// <summary>
        /// 公司
        /// </summary>
        public Company? Company { get; set; }
        /// <summary>
        /// 品牌
        /// </summary>
        public Brand? Brand { get; set; }
        /// <summary>
        /// 附件Id列表
        /// </summary>
        public IEnumerable<long>? AttachmentIds { get; set; }
    }
}
