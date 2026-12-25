namespace MXERP.Application.Summarys
{
    public class PurchaseBatchSummary
    {
        /// <summary>
        /// 采购批次
        /// </summary>
        public PurchaseBatch PurchaseBatch { get; set; } = default!;

        /// <summary>
        /// 部门
        /// </summary>
        public Department Department { get; set; } = default!;

        /// <summary>
        /// 门店
        /// </summary>
        public Store Store { get; set; } = default!;

        /// <summary>
        /// 公司
        /// </summary>
        public Company Company { get; set; } = default!;

        /// <summary>
        /// 客户组
        /// </summary>
        public CustomerGroup CustomerGroup { get; set; } = default!;

        /// <summary>
        /// 采购批次产品汇总列表
        /// </summary>
        public IEnumerable<PurchaseBatchSpuSummary> PurchaseBatchSpuSummarys { get; set; } = [];

        /// <summary>
        /// 采购批次明细汇总列表
        /// </summary>
        public List<PurchaseBatchItemSummary> PurchaseBatchItemSummarys { get; set; } = [];

        /// <summary>
        /// 审核日志
        /// </summary>
        public IEnumerable<AuditLog> AuditLogs { get; set; } = [];

        /// <summary>
        /// 采购批次明细汇总
        /// </summary>
        public PurchaseBatchItemSummary PurchaseBatchItemSummary { get; set; } = default!;

        /// <summary>
        /// 关联Id
        /// </summary>
        public long? RelationId { get; set; }

        /// <summary>
        /// 关联项Id
        /// </summary>
        public long? RelationItemId { get; set; }

        /// <summary>
        /// 待出库数量
        /// </summary>
        public double PendingLeaveStockQty { get; set; }
    }
}
