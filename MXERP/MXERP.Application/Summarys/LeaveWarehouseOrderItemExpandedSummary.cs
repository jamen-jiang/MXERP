namespace MXERP.Application.Summarys
{
    public class LeaveWarehouseOrderItemExpandedSummary
    {
        public LeaveWarehouseOrderItem LeaveWarehouseOrderItem { get; set; } = default!;
        public LeaveStockBatch LeaveStockBatch { get; set; } = default!;
        public SalesSpu SalesSpu { get; set; } = default!;
        public Spu Spu { get; set; } = default!;
        public LeaveWarehouseOrder LeaveWarehouseOrder { get; set; } = default!;
        public Company Company { get; set; } = default!;
        public Company SendCompany { get; set; } = default!;
        public Company DeliveryCompany { get; set; } = default!;
        public Currency Currency { get; set; } = default!;
    }
}
