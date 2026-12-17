namespace MXERP.Application.Summarys
{
    public class EnterStockLogView
    {
        /// <summary>
        /// 入库单
        /// </summary>
        public EnterStockOrder EnterStockOrder { get; set; } = default!;
        /// <summary>
        /// 入库单明细
        /// </summary>
        public EnterStockOrderItem EnterStockOrderItem { get; set; } = default!;
    }
}