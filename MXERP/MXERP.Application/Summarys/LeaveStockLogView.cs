namespace MXERP.Application.Summarys
{
    public class LeaveStockLogView
    {
        /// <summary>
        /// 出库单
        /// </summary>
        public LeaveStockOrder LeaveStockOrder { get; set; } = default!;
        /// <summary>
        /// 出库单明细
        /// </summary>
        public LeaveStockOrderItem LeaveStockOrderItem { get; set; } = default!;
    }
}