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

        public LeaveStockPlan? LeaveStockPlan { get; set; }
        public PurchasePlan? PurchasePlan { get; set; }
    }
}