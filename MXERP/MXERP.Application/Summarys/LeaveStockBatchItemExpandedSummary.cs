namespace MXERP.Application.Summarys
{
    public class LeaveStockBatchItemExpandedSummary
    {
        /// <summary>
        /// 出库批次Id
        /// </summary>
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
        /// 仓库Id
        /// </summary>
        public long WarehouseId { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public double Qty { get; set; }

        /// <summary>
        /// 已出库数量
        /// </summary>
        public double LeaveStockQty { get; set; }

        /// <summary>
        /// 开单数量
        /// </summary>
        public double BillingQty { get; set; }

        /// <summary>
        /// 出库批次
        /// </summary>
        public LeaveStockBatch LeaveStockBatch { get; set; } = default!;
        /// <summary>
        /// 门店
        /// </summary>
        public Store Store { get; set; } = default!;
        /// <summary>
        /// 公司
        /// </summary>
        public Company Company { get; set; } = default!;
        /// <summary>
        /// 部门汇总
        /// </summary>
        public DepartmentSummary DepartmentSummary { get; set; } = default!;
        /// <summary>
        /// 销售产品
        /// </summary>
        public SalesSpu SalesSpu { get; set; } = default!;
        /// <summary>
        /// 客人产品
        /// </summary>
        public CustomerSpu CustomerSpu { get; set; } = default!;
        /// <summary>
        /// 产品
        /// </summary>
        public Spu Spu { get; set; } = default!;
        /// <summary>
        /// 仓库
        /// </summary>
        public Warehouse Warehouse { get; set; } = default!;
    }
}
