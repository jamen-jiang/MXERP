namespace MXERP.Application.Summarys
{
    public class LeaveWarehouseOrderSummary
    {
        public LeaveWarehouseOrder LeaveWarehouseOrder { get; set; } = default!;
        public Company Company { get; set; } = default!;
        public Company SendCompany { get; set; } = default!;
        public Company DeliveryCompany { get; set; } = default!;
        public Currency Currency { get; set; } = default!;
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