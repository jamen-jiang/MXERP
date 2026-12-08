namespace MXERP.Application.Views
{
    public class LeaveStockPlanView
    {
        public LeaveStockPlan LeaveStockPlan { get; set; } = default!;
        public Department Department { get; set; } = default!;
        public Store Store { get; set; } = default!;
        public Company Company { get; set; } = default!;
        public List<LeaveStockPlanItemView> LeaveStockPlanItemViews { get; set; } = [];

        /// <summary>
        /// 产品列表
        /// </summary>
        public string SkuItems { get; set; } = string.Empty;
    }
}