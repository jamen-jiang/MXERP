using PackingSlipEntity = MXERP.Domain.PackingSlips.PackingSlip;
using StoreEntity = MXERP.Domain.Stores.Store;

namespace MXERP.Infrastructure.PackingSlips;

/// <summary>
/// 装箱单左连接门店的投影形状
/// </summary>
/// <remarks>
/// 对应 Java PackingSlipQueryMapper.xml 的 FROM PackingSlip p LEFT JOIN Store s ON s.Id = p.StoreId。
/// </remarks>
public sealed class PackingSlipJoinShape
{
    /// <summary>
    /// 装箱单
    /// </summary>
    public PackingSlipEntity PackingSlip { get; set; } = null!;

    /// <summary>
    /// 门店(可能为空)
    /// </summary>
    public StoreEntity? Store { get; set; }
}
