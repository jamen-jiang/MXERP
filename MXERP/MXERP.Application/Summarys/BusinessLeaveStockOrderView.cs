namespace MXERP.Application.Summarys
{
    public class BusinessLeaveStockOrderView
    {
        /// <summary>
        /// 业务单Id
        /// </summary>
        public long? BusinessOrderId { get; set; }

        /// <summary>
        /// 业务单项Id
        /// </summary>
        public long? BusinessOrderItemId { get; set; }

        /// <summary>
        /// 业务单号
        /// </summary>
        public string? BusinessOrderNumber { get; set; }

        /// <summary>
        /// 业务单客户单号
        /// </summary>
        public string? CustomerOrderNumber { get; set; }

        /// <summary>
        /// 业务单客户PO号
        /// </summary>
        public string? CustomerPONumber { get; set; }

        /// <summary>
        /// 公司订单编号
        /// </summary>
        public string? OrderRef { get; set; }

        /// <summary>
        /// 客户流水号
        /// </summary>
        public string? CustomerSerialNumber { get; set; }

        /// <summary>
        /// 业务单类型
        /// </summary>
        public string? BusinessOrderType { get; set; }

        /// <summary>
        /// 客户代码
        /// </summary>
        public string? CustomerCode { get; set; }

        /// <summary>
        /// 父级客户代码
        /// </summary>
        public string? ParentCustomerCode { get; set; }

        /// <summary>
        /// 产品类型
        /// </summary>
        public string? ProductType { get; set; }

        /// <summary>
        /// 销售镜种客户代码
        /// </summary>
        public string? SalesLensCustomerCode { get; set; }

        /// <summary>
        /// 销售镜种代码
        /// </summary>
        public string? SalesLensCode { get; set; }

        /// <summary>
        /// 客人镜种代码
        /// </summary>
        public string? CustomerLensCode { get; set; }
        /// <summary>
        /// 出库单
        /// </summary>
        public LeaveStockOrder LeaveStockOrder { get; set; } = default!;
    }
}