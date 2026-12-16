namespace MXERP.Application.Summarys
{
    public class LeaveWarehouseOrderItemSummary
    {
        public LeaveWarehouseOrderItem LeaveWarehouseOrderItem { get; set; } = default!;
        public LeaveStockBatch LeaveStockBatch { get; set; } = default!;
        public SalesSpu SalesSpu { get; set; } = default!;
        public Spu Spu { get; set; } = default!;
        public Company Company { get; set; } = default!;
        public Currency Currency { get; set; } = default!;
    }
}