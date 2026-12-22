namespace MXERP.Application.Summarys
{
    public class BulkOrderItemSummary
    {
        /// <summary>
        /// 批量订单明细
        /// </summary>
        public BulkOrderItem BulkOrderItem { get; set; } = default!;

        /// <summary>
        /// 销售产品
        /// </summary>
        public SalesSpu SalesSpu { get; set; } = default!;

        /// <summary>
        /// 客人产品
        /// </summary>
        public CustomerSpu? CustomerSpu { get; set; }

        /// <summary>
        /// 品牌
        /// </summary>
        public Brand? Brand { get; set; }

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

        /// <summary>
        /// 批量订单明细规格汇总列表
        /// </summary>
        public IEnumerable<BulkOrderItemSkuSummary> BulkOrderItemSkuSummarys { get; set; } = [];

        /// <summary>
        /// 附件Id列表
        /// </summary>
        public IEnumerable<long> AttachmentIds { get; set; } = [];

        /// <summary>
        /// 待出库数量
        /// </summary>
        public double PendingLeaveStockQty { get; set; }

        ///// <summary>
        ///// 待采购数量
        ///// </summary>
        //public double PendingPurchaseQty { get; set; }

        ///// <summary>
        ///// 已采购数量
        ///// </summary>
        //public double PurchaseQty { get; set; }
    }
}
