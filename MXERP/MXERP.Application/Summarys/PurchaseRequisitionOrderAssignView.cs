namespace MXERP.Application.Summarys
{
    public class PurchaseRequisitionOrderAssignView
    {
        /// <summary>
        /// 申购单Id
        /// </summary>
        public long PurchaseRequisitionOrderId { get; set; }

        /// <summary>
        /// 申购单项Id
        /// </summary>
        public long PurchaseRequisitionOrderItemId { get; set; }

        /// <summary>
        /// 产品代码
        /// </summary>
        public string ProductCode { get; set; } = string.Empty;

        /// <summary>
        /// 产品名称
        /// </summary>
        public string ProductName { get; set; } = string.Empty;

        /// <summary>
        /// 仓库代码
        /// </summary>
        public string WarehouseCode { get; set; } = string.Empty;

        /// <summary>
        /// 申购单分配项视图列表
        /// </summary>
        public IEnumerable<PurchaseRequisitionOrderAssignItemView> PurchaseRequisitionOrderAssignItems { get; set; } =
        [];
    }

    public class PurchaseRequisitionOrderAssignItemView
    {
        /// <summary>
        /// 类型
        /// </summary>
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// 数量
        /// </summary>
        public double Qty { get; set; }
    }
}