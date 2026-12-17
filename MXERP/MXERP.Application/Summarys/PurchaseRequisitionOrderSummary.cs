namespace MXERP.Application.Summarys
{
    public class PurchaseRequisitionOrderSummary
    {
        /// <summary>
        /// 申购单
        /// </summary>
        public PurchaseRequisitionOrder PurchaseRequisitionOrder { get; set; } = default!;
        /// <summary>
        /// 部门
        /// </summary>
        public Department Department { get; set; } = default!;
        /// <summary>
        /// 公司
        /// </summary>
        public Company Company { get; set; } = default!;
        /// <summary>
        /// 工作
        /// </summary>
        public Work Work { get; set; } = default!;
        /// <summary>
        /// 申购单明细汇总列表
        /// </summary>
        public IEnumerable<PurchaseRequisitionOrderItemSummary> PurchaseRequisitionOrderItemSummarys { get; set; } = [];
        /// <summary>
        /// 审核日志
        /// </summary>
        public IEnumerable<AuditLog> AuditLogs { get; set; } = [];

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
                if (CurrentSeq == 0)
                {
                    return string.Empty;
                }

                string sequencePart = CurrentSeq.ToString().PadLeft(3, '0');
                if (sequencePart.Length > 3)
                {
                    sequencePart = sequencePart[^3..];
                }

                return (Department?.NumberCode ?? string.Empty)
                    + "-"
                    + PurchaseRequisitionOrder.CreationTime.ToString("yyMM")
                    + sequencePart;
            }
        }

        /// <summary>
        /// 待出库数量
        /// </summary>
        public double PendingLeaveStockQty { get; set; }

        ///// <summary>
        ///// 待采购数量
        ///// </summary>
        //public double PendingPurchaseQty { get; set; }

        ///// <summary>
        ///// 已采购数量
        ///// </summary>
        //public double PurchaseQty { get; set; }
    }
}
