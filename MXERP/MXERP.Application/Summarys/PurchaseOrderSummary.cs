namespace MXERP.Application.Summarys
{
    public class PurchaseOrderSummary
    {
        /// <summary>
        /// 采购订单
        /// </summary>
        public PurchaseOrder PurchaseOrder { get; set; } = default!;
        /// <summary>
        /// 职位
        /// </summary>
        public Position Position { get; set; } = default!;
        /// <summary>
        /// 公司
        /// </summary>
        public Company Company { get; set; } = default!;
        /// <summary>
        /// 供应商
        /// </summary>
        public Supplier Supplier { get; set; } = default!;
        /// <summary>
        /// 采购订单明细汇总列表
        /// </summary>
        public IEnumerable<PurchaseOrderItemSummary> PurchaseOrderItemSummarys { get; set; } = [];
        /// <summary>
        /// 审核日志
        /// </summary>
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
