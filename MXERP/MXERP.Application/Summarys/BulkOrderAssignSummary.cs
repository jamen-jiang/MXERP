namespace MXERP.Application.Summarys
{
    public class BulkOrderAssignSummary
    {
        /// <summary>
        /// 批量订单Id
        /// </summary>
        public long BulkOrderId { get; set; }

        /// <summary>
        /// 批量订单项Id
        /// </summary>
        public long BulkOrderItemId { get; set; }

        /// <summary>
        /// 出库计划
        /// </summary>
        public LeaveStockPlan? LeaveStockPlan { get; set; }
        /// <summary>
        /// 采购计划
        /// </summary>
        public PurchasePlan? PurchasePlan { get; set; }
    }
}