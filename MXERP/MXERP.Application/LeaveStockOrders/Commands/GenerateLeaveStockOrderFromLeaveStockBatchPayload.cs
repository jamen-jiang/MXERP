using MXERP.Application.Common.Commands;

namespace MXERP.Application.LeaveStockOrders.Commands;

/// <summary>
/// 出库批次生成出库单载荷: 对应 Java 侧 GenerateLeaveStockOrderFromLeaveStockBatchPayload
/// </summary>
public sealed class GenerateLeaveStockOrderFromLeaveStockBatchPayload
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="leaveStockBatchId">出库批次Id</param>
    /// <param name="skuInfos">项列表</param>
    public GenerateLeaveStockOrderFromLeaveStockBatchPayload(long leaveStockBatchId, List<UniqueSkuInfoPayload> skuInfos)
    {
        LeaveStockBatchId = leaveStockBatchId;
        SkuInfos = skuInfos ?? [];
    }

    /// <summary>
    /// 出库批次Id
    /// </summary>
    public long LeaveStockBatchId { get; private set; }

    /// <summary>
    /// 项列表
    /// </summary>
    public List<UniqueSkuInfoPayload> SkuInfos { get; private set; }
}
