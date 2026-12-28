namespace MXERP.Application.Summarys
{
    public class LeaveWarehouseOrderItemSummary
    {
        /// <summary>
        /// 出库仓库订单明细
        /// </summary>
        public LeaveWarehouseOrderItem LeaveWarehouseOrderItem { get; set; } = default!;

        /// <summary>
        /// 出库批次
        /// </summary>
        public LeaveStockBatch LeaveStockBatch { get; set; } = default!;

        /// <summary>
        /// 销售产品
        /// </summary>
        public SalesSpu SalesSpu { get; set; } = default!;

        /// <summary>
        /// 产品
        /// </summary>
        public Spu Spu { get; set; } = default!;

        /// <summary>
        /// 公司
        /// </summary>
        public CustomerGroup CustomerGroup { get; set; } = default!;

        /// <summary>
        /// 币种
        /// </summary>
        public Currency Currency { get; set; } = default!;

        /// <summary>
        /// 仓库
        /// </summary>
        public Warehouse Warehouse { get; set; } = default!;
    }
}
