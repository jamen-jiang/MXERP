using System.ComponentModel;

namespace MXERP.Domain.Common.Enums;

/// <summary>
/// 数量类型: 对应 Java 侧 QtyTypeEnum, 成员名即 Java 的 code(用于按类型取不同口径的数量)
/// </summary>
public enum QtyTypeEnum
{
    /// <summary>
    /// 数量
    /// </summary>
    [Description("数量")]
    Qty,

    /// <summary>
    /// 冻结库存数量
    /// </summary>
    [Description("冻结库存数量")]
    FreezeQty,

    /// <summary>
    /// 上限库存数量
    /// </summary>
    [Description("上限库存数量")]
    UpperLimitQty,

    /// <summary>
    /// 下限库存数量
    /// </summary>
    [Description("下限库存数量")]
    LowerLimitQty,

    /// <summary>
    /// 已入库数量
    /// </summary>
    [Description("已入库数量")]
    EnterStockQty,

    /// <summary>
    /// 已出货数量
    /// </summary>
    [Description("已出货数量")]
    LeaveStockQty,

    /// <summary>
    /// 已采购数量
    /// </summary>
    [Description("已采购数量")]
    PurchaseQty,

    /// <summary>
    /// 盘盈数量
    /// </summary>
    [Description("盘盈数量")]
    ProfitQty,

    /// <summary>
    /// 盘亏数量
    /// </summary>
    [Description("盘亏数量")]
    LossQty,

    /// <summary>
    /// 抽仓数量
    /// </summary>
    [Description("抽仓数量")]
    DeductQty,

    /// <summary>
    /// 订购数量
    /// </summary>
    [Description("订购数量")]
    CustomizedQty,

    /// <summary>
    /// 欠数
    /// </summary>
    [Description("欠数")]
    OweQty,

    /// <summary>
    /// 实际库存
    /// </summary>
    [Description("实际库存")]
    ActualQty,

    /// <summary>
    /// 冲销数量
    /// </summary>
    [Description("冲销数量")]
    ReversalQty,

    /// <summary>
    /// 待出货数量
    /// </summary>
    [Description("待出货数量")]
    PendingLeaveStockQty,

    /// <summary>
    /// 可出货数量
    /// </summary>
    [Description("可出货数量")]
    CanLeaveStockQty
}
