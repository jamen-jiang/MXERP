namespace MXERP.Application.Summarys
{
    public class LeaveStockBatchSpuSummary
    {
        public long LeaveStockBatchId { get; set; }

        /// <summary>
        /// 销售产品Id
        /// </summary>
        public long? SalesSpuId { get; set; }

        /// <summary>
        /// 客人产品Id
        /// </summary>
        public long? CustomerSpuId { get; set; }

        /// <summary>
        /// 产品Id
        /// </summary>
        public long SpuId { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public double Qty { get; set; }

        /// <summary>
        /// 出库数量
        /// </summary>
        public double LeaveStockQty { get; set; }

        /// <summary>
        /// 开单片数
        /// </summary>
        public double BillingQty { get; set; }

        /// <summary>
        /// 仓库Id
        /// </summary>
        public long WarehouseId { get; set; }
        public SalesSpu SalesSpu { get; set; } = default!;
        public CustomerSpu CustomerSpu { get; set; } = default!;
        public Brand Brand { get; set; } = default!;
        public Spu Spu { get; set; } = default!;
        public Supplier Supplier { get; set; } = default!;
        public Warehouse Warehouse { get; set; } = default!;
    }
}
