namespace MXERP.Application.Summarys
{
    public class PurchaseOrderSummary
    {
        public PurchaseOrder PurchaseOrder { get; set; } = default!;
        public Position Position { get; set; } = default!;
        public Company Company { get; set; } = default!;
        public Supplier Supplier { get; set; } = default!;
        public IEnumerable<PurchaseOrderItemSummary> PurchaseOrderItemSummarys { get; set; } = [];
        public IEnumerable<AuditLog> AuditLogs { get; set; } = [];

        /// <summary>
        /// 仓位代码
        /// </summary>
        public string? PositionCode { get; set; }

        /// <summary>
        /// 当前序列
        /// </summary>
        public int CurrentSeq { get; set; }

        /// <summary>
        /// 流水号
        /// </summary>
        public string SerialNumber
        {
            get
            {
                return CurrentSeq == 0
                    ? ""
                    : Company.Code
                        + "-"
                        + (PositionCode.IsNullOrWhiteSpace() ? "" : PositionCode + "-")
                        + PurchaseOrder.CreationTime.ToString("yyMM")
                        + CurrentSeq.ToString().PadLeft(3, '0');
            }
        }

        /// <summary>
        /// 产品列表
        /// </summary>
        public string SkuItems { get; set; } = string.Empty;

        /// <summary>
        /// 关联单号
        /// </summary>
        public string? RelationNumber { get; set; }
    }
}
