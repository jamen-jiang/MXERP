namespace MXERP.Application.Summarys
{
    public class LeaveStockPlanItemSummary : SkuInfoSummary
    {
        /// <summary>
        /// 出库计划明细
        /// </summary>
        public LeaveStockPlanItem LeaveStockPlanItem { get; set; } = default!;
        /// <summary>
        /// 销售产品
        /// </summary>
        public SalesSpu SalesSpu { get; set; } = default!;
        /// <summary>
        /// 客人产品
        /// </summary>
        public CustomerSpu CustomerSpu { get; set; } = default!;
        /// <summary>
        /// 品牌
        /// </summary>
        public Brand Brand { get; set; } = default!;
    }
}