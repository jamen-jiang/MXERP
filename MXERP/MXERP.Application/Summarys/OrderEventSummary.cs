namespace MXERP.Application.Summarys
{
    public class OrderEventSummary
    {
        /// <summary>
        /// 订单事件
        /// </summary>
        public OrderEvent OrderEvent { get; set; } = default!;
        /// <summary>
        /// 部门列表
        /// </summary>
        public List<DepartmentSummary> Departments { get; set; } = [];
        /// <summary>
        /// 订单事件明细汇总列表
        /// </summary>
        public List<OrderEventItemSummary> OrderEventItemSummarys { get; set; } = [];
    }
}