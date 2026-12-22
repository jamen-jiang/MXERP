namespace MXERP.Application.Summarys
{
    public class BulkOrderItemSkuSummary
    {
        /// <summary>
        /// 批量订单明细规格
        /// </summary>
        public BulkOrderItemSalesSku BulkOrderItemSku { get; set; } = default!;

        /// <summary>
        /// 销售产品
        /// </summary>
        public SalesSpu SalesSpu { get; set; } = default!;

        /// <summary>
        /// 批量订单Id
        /// </summary>
        public long BulkOrderId { get; set; }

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
