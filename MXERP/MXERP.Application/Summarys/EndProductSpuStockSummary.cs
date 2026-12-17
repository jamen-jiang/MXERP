namespace MXERP.Application.Summarys
{
    public class EndProductSpuStockSummary
    {
        /// <summary>
        /// 度数类型
        /// </summary>
        public string DegreesType { get; set; } = string.Empty;

        /// <summary>
        /// 产品Id
        /// </summary>
        public long SpuId { get; set; }

        /// <summary>
        /// 仓库Id
        /// </summary>
        public long WarehouseId { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public double Qty { get; set; }

        /// <summary>
        /// 冻结库存
        /// </summary>
        public double FreezeQty { get; set; }

        /// <summary>
        /// 实际库存
        /// </summary>
        public double ActualQty
        {
            get { return Qty - FreezeQty; }
        }

        /// <summary>
        /// 上限库存
        /// </summary>
        public double UpperLimitQty { get; set; }

        /// <summary>
        /// 上限库存
        /// </summary>
        public double LowerLimitQty { get; set; }
        /// <summary>
        /// 产品
        /// </summary>
        public Spu Spu { get; set; } = default!;
        /// <summary>
        /// 供应商
        /// </summary>
        public Supplier Supplier { get; set; } = default!;
        /// <summary>
        /// 仓库
        /// </summary>
        public Warehouse Warehouse { get; set; } = default!;
    }
}