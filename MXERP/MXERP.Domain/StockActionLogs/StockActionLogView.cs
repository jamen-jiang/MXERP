using MXERP.Domain.Common.ValueObjects;

namespace MXERP.Domain.StockActionLogs;

/// <summary>
/// 出入库记录视图: 出库单 + 入库单 UNION ALL 后的明细
/// </summary>
/// <remarks>
/// 对应数据库视图 StockActionLogView(db/migration/R__create_StockActionLogView.sql)。
/// 出库分支取 LeaveStockOrder/LeaveStockOrderItem/LeaveStockOrderRelation/LeaveStockBatch, 入库分支取 EnterStockOrder/EnterStockOrderItem;
/// 两个分支按 Status = 'Finished' 过滤, Qty 在出库分支优先取批次关联数量, DegreesType 由 SpecAttributes 的 SPH 推导。
/// 视图没有唯一键(同一单据下可能出现完全相同的行), 所以按 keyless 实体映射, 只读不写。
/// </remarks>
public class StockActionLogView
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
    /// SkuId
    /// </summary>
    public long? SkuId { get; set; }

    /// <summary>
    /// 仓库Id
    /// </summary>
    public long? WarehouseId { get; set; }

    /// <summary>
    /// 出入库数量
    /// </summary>
    public double? Qty { get; set; }

    /// <summary>
    /// Sku 属性值(JSON, 可空)
    /// </summary>
    public SpecAttributeVO? SpecAttributes { get; set; }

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

    /// <summary>
    /// 正负散(+/- 或 -/-)
    /// </summary>
    public string? DegreesType { get; set; }
}
