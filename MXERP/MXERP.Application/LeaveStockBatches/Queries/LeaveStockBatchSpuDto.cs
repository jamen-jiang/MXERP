namespace MXERP.Application.LeaveStockBatches.Queries
{
    public class LeaveStockBatchSpuDto
    {
        /// <summary>
        /// 出库批次Id
        /// </summary>
        public long LeaveStockBatchId { get; set; }

        /// <summary>
        /// 销售产品Id
        /// </summary>
        public long? SalesSpuId { get; set; }

        /// <summary>
        /// 销售产品代码
        /// </summary>
        public string? SalesSpuCode { get; set; }

        /// <summary>
        /// 销售产品名称
        /// </summary>
        public string? SalesSpuName { get; set; }

        /// <summary>
        /// 销售产品描述
        /// </summary>
        public string? SalesSpuDescription { get; set; }

        /// <summary>
        /// 客人产品Id(可空)
        /// </summary>
        public long? CustomerSpuId { get; set; }

        /// <summary>
        /// 客人产品代码(可空)
        /// </summary>
        public string? CustomerSpuCode { get; set; }

        /// <summary>
        /// 客人产品镜袋编号(可空)
        /// </summary>
        public string? CustomerSpuBagNumber { get; set; }

        /// <summary>
        /// 品牌Id(可空)
        /// </summary>
        public long? BrandId { get; set; }

        /// <summary>
        /// 品牌代码(可空)
        /// </summary>
        public string? BrandCode { get; set; }

        /// <summary>
        /// 品牌名称(可空)
        /// </summary>
        public string? BrandName { get; set; }

        /// <summary>
        /// SkuId
        /// </summary>
        public long SkuId { get; set; }

        /// <summary>
        /// 产品Id
        /// </summary>
        public long SpuId { get; set; }

        /// <summary>
        /// 产品代码
        /// </summary>
        public string SpuCode { get; set; } = string.Empty;

        /// <summary>
        /// 产品名称
        /// </summary>
        public string SpuName { get; set; } = string.Empty;

        /// <summary>
        /// 产品描述
        /// </summary>
        public string SpuDescription { get; set; } = string.Empty;

        /// <summary>
        /// 供应商Id
        /// </summary>
        public long? SupplierId { get; set; }

        /// <summary>
        /// 供应商代码
        /// </summary>
        public string SupplierCode { get; set; } = string.Empty;

        /// <summary>
        /// 供应商旧代码
        /// </summary>
        public string? SupplierOldCode { get; set; }

        /// <summary>
        /// 供应商名称
        /// </summary>
        public string SupplierName { get; set; } = string.Empty;

        /// <summary>
        /// 仓库Id
        /// </summary>
        public long WarehouseId { get; set; }

        /// <summary>
        /// 仓库代码
        /// </summary>
        public string WarehouseCode { get; set; } = string.Empty;

        /// <summary>
        /// 仓库名称
        /// </summary>
        public string WarehouseName { get; set; } = string.Empty;

        /// <summary>
        /// 数量
        /// </summary>
        public double Qty { get; set; }

        /// <summary>
        /// 出库数量
        /// </summary>
        public double LeaveStockQty { get; set; }

        /// <summary>
        /// 开单片数
        /// </summary>
        public double BillingQty { get; set; }
    }
}
