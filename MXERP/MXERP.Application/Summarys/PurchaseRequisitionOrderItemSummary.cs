namespace MXERP.Application.Summarys
{
    public class PurchaseRequisitionOrderItemSummary : SkuInfoSummary
    {
        /// <summary>
        /// 申购单明细
        /// </summary>
        public PurchaseRequisitionOrderItem PurchaseRequisitionOrderItem { get; set; } = default!;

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