using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.LeaveStockBatches;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.LeaveStockBatches.Commands;

/// <summary>
/// 同步出库批次工序命令
/// </summary>
public sealed class SyncLeaveStockBatchWorkStepsCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">出库批次Id</param>
    public SyncLeaveStockBatchWorkStepsCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 出库批次Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 同步出库批次工序命令处理器
/// </summary>
[TransientService]
public sealed class SyncLeaveStockBatchWorkStepsCommandHandler : ICommandHandler<SyncLeaveStockBatchWorkStepsCommand>
{
    private readonly ILeaveStockBatchDomainService _leaveStockBatchDomainService;
    private readonly ILeaveStockBatchRepository _leaveStockBatchRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="leaveStockBatchDomainService">出库批次领域服务</param>
    /// <param name="leaveStockBatchRepository">出库批次仓储</param>
    public SyncLeaveStockBatchWorkStepsCommandHandler(ILeaveStockBatchDomainService leaveStockBatchDomainService, ILeaveStockBatchRepository leaveStockBatchRepository)
    {
        _leaveStockBatchDomainService = leaveStockBatchDomainService;
        _leaveStockBatchRepository = leaveStockBatchRepository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.LeaveStockBatch, "command.Id")]
    public async Task HandleAsync(SyncLeaveStockBatchWorkStepsCommand command, CancellationToken cancellationToken)
    {
        LeaveStockBatch model = await _leaveStockBatchDomainService.SyncLeaveStockBatchWorkStepsAsync(command.Id, cancellationToken);
        await _leaveStockBatchRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
