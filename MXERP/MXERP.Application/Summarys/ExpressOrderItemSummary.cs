namespace MXERP.Application.Summarys
{
    public class ExpressOrderItemSummary
    {
        /// <summary>
        /// 快递单明细
        /// </summary>
        public ExpressOrderItem ExpressOrderItem { get; set; } = default!;
        /// <summary>
        /// 快递单
        /// </summary>
        public ExpressOrder ExpressOrder { get; set; } = default!;
    }
}
