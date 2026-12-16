namespace MXERP.Application.Summarys
{
    public class LeaveStockBatchBillSummary
    {
        public string Key { get; set; } = string.Empty;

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
        /// 数量
        /// </summary>
        public double Qty { get; set; }

        public LeaveStockBatch LeaveStockBatch { get; set; } = default!;
        public Store Store { get; set; } = default!;
        public Company Company { get; set; } = default!;

        public DepartmentSummary DepartmentSummary { get; set; } = default!;
        public SalesSpu SalesSpu { get; set; } = default!;
        public CustomerSpu CustomerSpu { get; set; } = default!;
        public Spu Spu { get; set; } = default!;
    }
}