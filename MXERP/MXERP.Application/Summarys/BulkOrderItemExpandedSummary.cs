namespace MXERP.Application.Summarys
{
    public class BulkOrderItemExpandedSummary
    {
        /// <summary>
        /// 批量订单明细
        /// </summary>
        public BulkOrderItem BulkOrderItem { get; set; } = default!;
        /// <summary>
        /// 批量订单
        /// </summary>
        public BulkOrder BulkOrder { get; set; } = default!;
        /// <summary>
        /// 门店
        /// </summary>
        public Store? Store { get; set; }
        /// <summary>
        /// 客户分组
        /// </summary>
        public CustomerGroup? CustomerGroup { get; set; }
        /// <summary>
        /// 销售产品
        /// </summary>
        public SalesSpu? SalesSpu { get; set; }
        /// <summary>
        /// 客人产品
        /// </summary>
        public CustomerSpu? CustomerSpu { get; set; }
        /// <summary>
        /// 产品
        /// </summary>
        public Spu? Spu { get; set; }
        /// <summary>
        /// 品牌
        /// </summary>
        public Brand? Brand { get; set; }
        /// <summary>
        /// 供应商
        /// </summary>
        public Supplier? Supplier { get; set; }
        /// <summary>
        /// 仓库
        /// </summary>
        public Warehouse? Warehouse { get; set; }
        /// <summary>
        /// 批量订单明细规格汇总列表
        /// </summary>
        public IEnumerable<BulkOrderItemSkuSummary> BulkOrderItemSkuSummarys { get; set; } = [];

        /// <summary>
        /// 待出库数量
        /// </summary>
        public double PendingLeaveStockQty { get; set; }
    }
}
