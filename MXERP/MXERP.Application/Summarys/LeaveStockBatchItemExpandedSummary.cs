namespace MXERP.Application.Summarys
{
    public class LeaveStockBatchItemExpandedSummary
    {
        /// <summary>
        /// 唯一键
        /// </summary>
        public string UniqueKey { get; set; } = string.Empty;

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
        /// 部门
        /// </summary>
        public Department? Department { get; set; }

        /// <summary>
        /// 门店
        /// </summary>
        public Store? Store { get; set; }

        /// <summary>
        /// 公司
        /// </summary>
        public Company? Company { get; set; }

        /// <summary>
        /// 客户组
        /// </summary>
        public CustomerGroup? CustomerGroup { get; set; }

        /// <summary>
        /// 销售产品
        /// </summary>
        public SalesSpu? SalesSpu { get; set; }

        /// <summary>
        /// 客人产品
        /// </summary>
        public CustomerSpu? CustomerSpu { get; set; }

        /// <summary>
        /// 品牌
        /// </summary>
        public Brand? Brand { get; set; }

        /// <summary>
        /// 产品
        /// </summary>
        public Spu? Spu { get; set; }

        /// <summary>
        /// 供应商
        /// </summary>
        public Supplier? Supplier { get; set; }

        /// <summary>
        /// 仓库
        /// </summary>
        public Warehouse? Warehouse { get; set; }

        /// <summary>
        /// 出库批次明细汇总列表
        /// </summary>
        public IEnumerable<LeaveStockBatchItemSummary> LeaveStockBatchItemSummarys { get; set; } =
        [];

        /// <summary>
        /// 出库批次工序汇总列表
        /// </summary>
        public IEnumerable<LeaveStockBatchWorkStepSummary> LeaveStockBatchWorkStepSummarys { get; set; } =
        [];

        /// <summary>
        /// 出库批次跟踪汇总列表
        /// </summary>
        public IEnumerable<LeaveStockBatchTrackingSummary> LeaveStockBatchTrackingSummarys { get; set; } =
        [];
    }
}
