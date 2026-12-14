using MXERP.Application.Common.Commands;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.PurchaseRequisitionOrders.Commands;

/// <summary>
/// 由申购单生成出库批次命令(对应 Java GenerateLeaveStockBatchFromPurchaseRequisitionOrderCommand)
/// </summary>
public sealed class GenerateLeaveStockBatchFromPurchaseRequisitionOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="purchaseRequisitionOrderId">申购单Id</param>
    /// <param name="skuInfos">产品列表</param>
    public GenerateLeaveStockBatchFromPurchaseRequisitionOrderCommand(long purchaseRequisitionOrderId, List<SkuInfoPayload> skuInfos)
    {
        PurchaseRequisitionOrderId = purchaseRequisitionOrderId;
        SkuInfos = skuInfos ?? [];
    }

    /// <summary>
    /// 申购单Id
    /// </summary>
    public long PurchaseRequisitionOrderId { get; private set; }

    /// <summary>
    /// 产品列表
    /// </summary>
    public List<SkuInfoPayload> SkuInfos { get; private set; }
}

/// <summary>
/// 由申购单生成出库批次命令处理器
/// </summary>
/// <remarks>
/// 与 Java 一致: Handler 为空操作(Java 侧 handle 方法体整段被注释)。
/// </remarks>
[TransientService]
public sealed class GenerateLeaveStockBatchFromPurchaseRequisitionOrderCommandHandler
    : ICommandHandler<GenerateLeaveStockBatchFromPurchaseRequisitionOrderCommand>
{
    /// <inheritdoc />
    public Task HandleAsync(GenerateLeaveStockBatchFromPurchaseRequisitionOrderCommand command, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
