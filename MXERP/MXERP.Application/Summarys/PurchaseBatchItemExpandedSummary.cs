namespace MXERP.Application.Summarys
{
    public class PurchaseBatchItemExpandedSummary
    {
        /// <summary>
        /// 唯一键
        /// </summary>
        public string UniqueKey { get; set; } = string.Empty;

        /// <summary>
        /// 采购批次Id
        /// </summary>
        public long PurchaseBatchId { get; set; }

        /// <summary>
        /// 销售产品Id
        /// </summary>
        public long? SalesSpuId { get; set; }

        /// <summary>
        /// 客人产品Id
        /// </summary>
        public long? CustomerSpuId { get; set; }

        /// <summary>
        /// 产品Id
        /// </summary>
        public long SpuId { get; set; }

        /// <summary>
        /// 仓库Id
        /// </summary>
        public long WarehouseId { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public double Qty { get; set; }

        /// <summary>
        /// 采购数量
        /// </summary>
        public double PurchaseQty { get; set; }

        /// <summary>
        /// 出库数量
        /// </summary>
        public double LeaveStockQty { get; set; }

        /// <summary>
        /// 待出库数量
        /// </summary>
        public double PendingLeaveStockQty { get; set; }

        /// <summary>
        /// 关联Id
        /// </summary>
        public long? RelationId { get; set; }

        /// <summary>
        /// 关联项Id
        /// </summary>
        public long? RelationItemId { get; set; }

        /// <summary>
        /// 采购批次
        /// </summary>
        public PurchaseBatch PurchaseBatch { get; set; } = default!;
        /// <summary>
        /// 部门
        /// </summary>
        public Department? Department { get; set; }
        /// <summary>
        /// 门店
        /// </summary>
        public Store? Store { get; set; }
        /// <summary>
        /// 公司
        /// </summary>
        public Company? Company { get; set; }
        /// <summary>
        /// 客户组
        /// </summary>
        public CustomerGroup? CustomerGroup { get; set; }
        /// <summary>
        /// 销售产品
        /// </summary>
        public SalesSpu? SalesSpu { get; set; }
        /// <summary>
        /// 客人产品
        /// </summary>
        public CustomerSpu? CustomerSpu { get; set; }
        /// <summary>
        /// 品牌
        /// </summary>
        public Brand? Brand { get; set; }
        /// <summary>
        /// 产品
        /// </summary>
        public Spu? Spu { get; set; }
        /// <summary>
        /// 供应商
        /// </summary>
        public Supplier? Supplier { get; set; }
        /// <summary>
        /// 仓库
        /// </summary>
        public Warehouse? Warehouse { get; set; }
        /// <summary>
        /// 采购批次项明细汇总列表
        /// </summary>
        public IEnumerable<PurchaseBatchItemSummary> PurchaseBatchItemSummarys { get; set; } = [];
    }
}
