namespace MXERP.Application.Summarys
{
    public class RetailOrderItemSummary
    {
        /// <summary>
        /// 零售订单明细
        /// </summary>
        public RetailOrderItem RetailOrderItem { get; set; } = default!;
        /// <summary>
        /// 销售产品
        /// </summary>
        public SalesSpu SalesSpu { get; set; } = default!;
        /// <summary>
        /// 客人产品
        /// </summary>
        public CustomerSpu CustomerSpu { get; set; } = default!;
        /// <summary>
        /// 品牌
        /// </summary>
        public Brand Brand { get; set; } = default!;
        /// <summary>
        /// 产品汇总
        /// </summary>
        public SpuSummary SpuSummary { get; set; } = default!;
        /// <summary>
        /// 仓库
        /// </summary>
        public Warehouse Warehouse { get; set; } = default!;

        /// <summary>
        /// 镜架位1(可空)
        /// </summary>
        public string? Shelf1 { get; set; }

        /// <summary>
        /// 镜架位2(可空)
        /// </summary>
        public string? Shelf2 { get; set; }
    }
}
