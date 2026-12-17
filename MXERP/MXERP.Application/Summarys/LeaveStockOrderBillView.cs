namespace MXERP.Application.Summarys
{
    public class LeaveStockOrderBillView
    {
        /// <summary>
        /// 出库单Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 产品类型
        /// </summary>
        public string ProductType { get; set; } = string.Empty;

        /// <summary>
        /// 出库单类型
        /// </summary>
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// 出库单号
        /// </summary>
        public string Number { get; set; } = string.Empty;

        /// <summary>
        /// 业务单Id
        /// </summary>
        public long? BusinessOrderId { get; set; }

        /// <summary>
        /// 业务单项Id
        /// </summary>
        public long? BusinessOrderItemId { get; set; }

        /// <summary>
        /// 业务单类型
        /// </summary>
        public string? BusinessOrderType { get; set; }

        /// <summary>
        /// 业务单号
        /// </summary>
        public string? BusinessOrderNumber { get; set; }

        /// <summary>
        /// 业务单客户单号
        /// </summary>
        public string? BusinessCustomerOrderNumber { get; set; }

        /// <summary>
        /// 业务单客户PO号
        /// </summary>
        public string? BusinessCustomerPONumber { get; set; }

        /// <summary>
        /// 公司订单编号
        /// </summary>
        public string? BusinessOrderRef { get; set; }

        /// <summary>
        /// 客户代码
        /// </summary>
        public string? CustomerCode { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        public string? CustomerName { get; set; }

        /// <summary>
        /// 父级客户代码
        /// </summary>
        public string? ParentCustomerCode { get; set; }

        /// <summary>
        /// 父级客户名称
        /// </summary>
        public string? ParentCustomerName { get; set; }

        /// <summary>
        /// 销售镜种客户代码
        /// </summary>
        public string? SalesLensCustomerCode { get; set; }

        /// <summary>
        /// 销售镜种代码
        /// </summary>
        public string? SalesLensCode { get; set; }

        /// <summary>
        /// 产品代码
        /// </summary>
        public string ProductCode { get; set; } = string.Empty;

        /// <summary>
        /// 数量
        /// </summary>
        public double Qty { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>
        /// 创建人Id
        /// </summary>
        public long CreatorId { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; } = string.Empty;

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreationTime { get; set; } = DateTime.Now;
    }
}