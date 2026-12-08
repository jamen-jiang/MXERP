namespace MXERP.Application.Views
{
    public class StockActionLogView : SkuInfoView
    {
        //public StockActionLog StockActionLog { get; set; } = default!;
        /// <summary>
        /// 产品类型
        /// </summary>
        public string ProductType { get; set; } = string.Empty;

        /// <summary>
        /// 出入库类型
        /// </summary>
        public string StockActionOrderType { get; set; } = string.Empty;

        /// <summary>
        /// 出入库Id
        /// </summary>
        public long StockActionOrderId { get; set; }

        /// <summary>
        /// 出入库单号
        /// </summary>
        public string StockActionOrderNumber { get; set; } = string.Empty;

        /// <summary>
        /// 关联类型
        /// </summary>
        public string? RelationType { get; set; }

        /// <summary>
        /// 业务类型
        /// </summary>
        public string BusinessType { get; set; } = string.Empty;

        /// <summary>
        /// 门店Id
        /// </summary>
        public long? StoreId { get; set; }

        /// <summary>
        /// 公司Id
        /// </summary>
        public long? CompanyId { get; set; }

        /// <summary>
        /// 产品Id
        /// </summary>
        public long SpuId { get; set; }

        /// <summary>
        /// SkuId
        /// </summary>
        public long SkuId { get; set; }

        /// <summary>
        /// 仓库Id
        /// </summary>
        public long WarehouseId { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public double Qty { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string? Remark { get; set; }

        /// <summary>
        /// 完成人
        /// </summary>
        public long? FinishedBy { get; set; }

        /// <summary>
        /// 完成人
        /// </summary>
        public string? FinishedByName { get; set; } = string.Empty;

        /// <summary>
        /// 完成时间
        /// </summary>
        public DateTime? FinishedOn { get; set; }

        public string DegreesType { get; set; } = string.Empty;
        public Store Store { get; set; } = default!;
        public Company Company { get; set; } = default!;
    }
}