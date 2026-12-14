using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.LeaveStockBatches;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.LeaveStockBatches.Commands;

/// <summary>
/// 打印出库批次命令
/// </summary>
public sealed class PrintLeaveStockBatchCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">出库批次Id</param>
    public PrintLeaveStockBatchCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 出库批次Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 打印出库批次命令处理器
/// </summary>
[TransientService]
public sealed class PrintLeaveStockBatchCommandHandler : ICommandHandler<PrintLeaveStockBatchCommand>
{
    private readonly ILeaveStockBatchRepository _leaveStockBatchRepository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="leaveStockBatchRepository">出库批次仓储</param>
    /// <param name="currentUser">当前用户</param>
    public PrintLeaveStockBatchCommandHandler(ILeaveStockBatchRepository leaveStockBatchRepository, ICurrentUser currentUser)
    {
        _leaveStockBatchRepository = leaveStockBatchRepository;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.LeaveStockBatch, "command.Id")]
    public async Task HandleAsync(PrintLeaveStockBatchCommand command, CancellationToken cancellationToken)
    {
        LeaveStockBatch model = await _leaveStockBatchRepository.FindAsync(command.Id, cancellationToken) ?? throw new UserFriendlyException($"出库批次:{command.Id}不存在!");
        model.Print(_currentUser.GetId(), _currentUser.Name ?? string.Empty);
        await _leaveStockBatchRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
