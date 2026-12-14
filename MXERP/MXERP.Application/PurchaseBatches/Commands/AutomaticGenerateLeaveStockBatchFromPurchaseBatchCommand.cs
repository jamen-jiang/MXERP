using MXERP.Domain.LeaveStockBatches;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.PurchaseBatches.Commands;

/// <summary>
/// 从采购批次自动生成出库批次
/// </summary>
public sealed class AutomaticGenerateLeaveStockBatchFromPurchaseBatchCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="purchaseBatchId">采购批次Id</param>
    public AutomaticGenerateLeaveStockBatchFromPurchaseBatchCommand(long purchaseBatchId)
    {
        PurchaseBatchId = purchaseBatchId;
    }

    /// <summary>
    /// 采购批次Id
    /// </summary>
    public long PurchaseBatchId { get; private set; }
}

/// <summary>
/// 从采购批次自动生成出库批次处理器
/// </summary>
[TransientService]
public sealed class AutomaticGenerateLeaveStockBatchFromPurchaseBatchCommandHandler : ICommandHandler<AutomaticGenerateLeaveStockBatchFromPurchaseBatchCommand>
{
    private readonly ILeaveStockBatchDomainService _domainService;
    private readonly ILeaveStockBatchRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">出库批次领域服务</param>
    /// <param name="repository">出库批次仓储</param>
    public AutomaticGenerateLeaveStockBatchFromPurchaseBatchCommandHandler(ILeaveStockBatchDomainService domainService, ILeaveStockBatchRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(AutomaticGenerateLeaveStockBatchFromPurchaseBatchCommand command, CancellationToken cancellationToken = default)
    {
        List<LeaveStockBatch> list = await _domainService.GenerateFromPurchaseBatchAsync(command.PurchaseBatchId, cancellationToken);
        foreach (LeaveStockBatch model in list)
        {
            await _repository.InsertAsync(model, autoSave: true, cancellationToken);
        }
    }
}
