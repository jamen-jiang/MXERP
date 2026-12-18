namespace MXERP.Domain.SpuStockActionLogs;

/// <summary>
/// Spu 出入库记录视图: 按单据 + 产品 + 仓库汇总后的出入库明细
/// </summary>
/// <remarks>
/// 对应数据库视图 SpuStockActionLogView(db/migration/R__create_SpuStockActionLogView.sql)。
/// 与 StockActionLogView 的区别: 不含 SkuId / SpecAttributes / DegreesType, 数量按单据 + 产品 + 仓库 GROUP BY 求和,
/// 且出库分支多一层 lso.Qty &lt;&gt; 0 与 lsoi.Qty &lt;&gt; 0 的过滤。
/// 视图没有唯一键, 所以按 keyless 实体映射, 只读不写。
/// </remarks>
public class SpuStockActionLogView
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 出入库类型(LeaveStockOrder / EnterStockOrder)
    /// </summary>
    public string StockActionOrderType { get; set; } = string.Empty;

    /// <summary>
    /// 出入库单据Id
    /// </summary>
    public long StockActionOrderId { get; set; }

    /// <summary>
    /// 出入库单据号
    /// </summary>
    public string StockActionOrderNumber { get; set; } = string.Empty;

    /// <summary>
    /// 关联类型(可空, 入库分支恒为 null)
    /// </summary>
    public string? RelationType { get; set; }

    /// <summary>
    /// 业务类型
    /// </summary>
    public string BusinessType { get; set; } = string.Empty;

    /// <summary>
    /// 门店Id(可空, 入库分支恒为 null)
    /// </summary>
    public long? StoreId { get; set; }

    /// <summary>
    /// 客户组Id(可空, 入库分支恒为 null)
    /// </summary>
    public long? CustomerGroupId { get; set; }

    /// <summary>
    /// 产品Id
    /// </summary>
    public long? SpuId { get; set; }

    /// <summary>
    /// 仓库Id
    /// </summary>
    public long? WarehouseId { get; set; }

    /// <summary>
    /// 出入库数量(汇总值)
    /// </summary>
    public double? Qty { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 完成人Id
    /// </summary>
    public long? FinisherId { get; set; }

    /// <summary>
    /// 完成人
    /// </summary>
    public string? Finisher { get; set; }

    /// <summary>
    /// 完成时间
    /// </summary>
    public DateTime? FinishedTime { get; set; }
}
