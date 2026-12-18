namespace MXERP.Application.Summarys
{
    public class LeaveStockPlanSummary
    {
        /// <summary>
        /// 出库计划
        /// </summary>
        public LeaveStockPlan LeaveStockPlan { get; set; } = default!;
        /// <summary>
        /// 部门
        /// </summary>
        public Department Department { get; set; } = default!;
        /// <summary>
        /// 门店
        /// </summary>
        public Store Store { get; set; } = default!;
        /// <summary>
        /// 公司
        /// </summary>
        public Company Company { get; set; } = default!;
        /// <summary>
        /// 客户组
        /// </summary>
        public CustomerGroup CustomerGroup { get; set; } = default!;
        /// <summary>
        /// 出库计划明细汇总列表
        /// </summary>
        public List<LeaveStockPlanItemSummary> LeaveStockPlanItemSummarys { get; set; } = [];

        /// <summary>
        /// 产品列表
        /// </summary>
        public string SkuItems { get; set; } = string.Empty;
    }
}
