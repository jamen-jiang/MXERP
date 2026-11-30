using MXERP.Domain.EnterStockOrders;
using MXERP.Domain.Spus;
using MXERP.Domain.Suppliers;
using MXERP.Domain.Warehouses;

namespace MXERP.Application.EnterStockOrders.Queries;

/// <summary>
/// 入库单项查询的中间形状: 项左连接产品/供应商/仓库
/// <para>对应 Java 侧 EnterStockOrderItemQueryMapper.xml 的 From 片段(三个 LEFT JOIN),
/// 供应商是由<b>产品</b>的 SupplierId 连出的, 与 Java 一致。</para>
/// </summary>
public sealed class EnterStockOrderItemJoinShape
{
    /// <summary>
    /// 入库单项
    /// </summary>
    public EnterStockOrderItem Item { get; set; } = null!;

    /// <summary>
    /// 产品(可空)
    /// </summary>
    public Spu? Spu { get; set; }

    /// <summary>
    /// 供应商(可空): 由产品的 SupplierId 连出
    /// </summary>
    public Supplier? Supplier { get; set; }

    /// <summary>
    /// 仓库(可空)
    /// </summary>
    public Warehouse? Warehouse { get; set; }
}
