namespace MXERP.Application.Views
{
    public class PurchaseRequisitionOrderSummary
    {
        public PurchaseRequisitionOrder PurchaseRequisitionOrder { get; set; } = default!;
        public Department Department { get; set; } = default!;
        public Company Company { get; set; } = default!;
        public Work Work { get; set; } = default!;
        public IEnumerable<PurchaseRequisitionOrderItemSummary> PurchaseRequisitionOrderItemViews { get; set; } = [];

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
                    : Department.Code
                        + "-"
                        + PurchaseRequisitionOrder.CreationTime.ToString("yyMM")
                        + CurrentSeq.ToString().PadLeft(3, '0');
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