namespace MXERP.Application.Views
{
    public class PurchaseBatchView
    {
        public PurchaseBatch PurchaseBatch { get; set; } = default!;
        public Department Department { get; set; } = default!;
        public Store Store { get; set; } = default!;
        public Company Company { get; set; } = default!;
        public List<PurchaseBatchItemView> PurchaseBatchItemViews { get; set; } = [];
        public IEnumerable<AuditLog> AuditLogs { get; set; } = [];
        public PurchaseBatchItemView PurchaseBatchItemView { get; set; } = default!;

        /// <summary>
        /// 产品列表
        /// </summary>
        public string SkuItems { get; set; } = string.Empty;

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