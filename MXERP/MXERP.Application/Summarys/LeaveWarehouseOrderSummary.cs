namespace MXERP.Application.Summarys
{
    public class LeaveWarehouseOrderSummary
    {
        /// <summary>
        /// 出库仓库订单
        /// </summary>
        public LeaveWarehouseOrder LeaveWarehouseOrder { get; set; } = default!;
        /// <summary>
        /// 公司
        /// </summary>
        public Company Company { get; set; } = default!;
        /// <summary>
        /// 发货公司
        /// </summary>
        public Company SendCompany { get; set; } = default!;
        /// <summary>
        /// 送货公司
        /// </summary>
        public Company DeliveryCompany { get; set; } = default!;
        /// <summary>
        /// 币种
        /// </summary>
        public Currency Currency { get; set; } = default!;
        /// <summary>
        /// 出库仓库订单明细汇总列表
        /// </summary>
        public IEnumerable<LeaveWarehouseOrderItemSummary> LeaveWarehouseOrderItemSummarys { get; set; } = [];

        ///// <summary>
        ///// 当前序列
        ///// </summary>
        //public int CurrentSeq { get; set; }

        ///// <summary>
        ///// 流水号
        ///// </summary>
        //public string SerialNumber
        //{
        //    get
        //    {
        //        return CurrentSeq == 0
        //            ? ""
        //            : (
        //                (
        //                    LeaveWarehouseOrder.Type
        //                    == LeaveWarehouseOrderTypeEnum.Normal.ToString()
        //                        ? "Y"
        //                        : "N"
        //                )
        //                + (
        //                    LeaveWarehouseOrder.ProductType == ProductTypeEnum.EndProduct.ToString()
        //                        ? "CP"
        //                    : LeaveWarehouseOrder.ProductType
        //                    == ProductTypeEnum.SemiProduct.ToString()
        //                        ? "BCP"
        //                    : "FL"
        //                )
        //                + "-CCD"
        //                + LeaveWarehouseOrder.CreationTime.ToString("yyMM")
        //                + CurrentSeq.ToString().PadLeft(4, '0')
        //            );
        //    }
        //}
    }
}