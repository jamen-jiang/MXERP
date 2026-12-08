namespace MXERP.Application.Views
{
    public class PurchasePlanView
    {
        public PurchasePlan PurchasePlan { get; set; } = default!;
        public Department Department { get; set; } = default!;
        public Store Store { get; set; } = default!;
        public Company Company { get; set; } = default!;
        public List<PurchasePlanItemView> PurchasePlanItemViews { get; set; } = [];

        /// <summary>
        /// 产品列表
        /// </summary>
        public string SkuItems { get; set; } = string.Empty;
    }
}