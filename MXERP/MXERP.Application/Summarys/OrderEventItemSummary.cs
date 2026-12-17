namespace MXERP.Application.Summarys
{
    public class OrderEventItemSummary
    {
        /// <summary>
        /// 订单事件明细
        /// </summary>
        public OrderEventItem OrderEventItem { get; set; } = default!;
        /// <summary>
        /// 公司列表
        /// </summary>
        public List<CompanySummary> Companies { get; set; } = [];
    }
}