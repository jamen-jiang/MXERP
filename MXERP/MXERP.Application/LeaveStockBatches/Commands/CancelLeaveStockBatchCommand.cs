using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.LeaveStockBatches;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.LeaveStockBatches.Commands;

/// <summary>
/// 取消出库批次命令
/// </summary>
public sealed class CancelLeaveStockBatchCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">出库批次Id</param>
    /// <param name="remark">备注(可空)</param>
    public CancelLeaveStockBatchCommand(long id, string? remark)
    {
        Id = id;
        Remark = remark;
    }

    /// <summary>
    /// 出库批次Id
    /// </summary>
    public long Id { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }
}

/// <summary>
/// 取消出库批次命令处理器
/// </summary>
[TransientService]
public sealed class CancelLeaveStockBatchCommandHandler : ICommandHandler<CancelLeaveStockBatchCommand>
{
    private readonly ILeaveStockBatchRepository _leaveStockBatchRepository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="leaveStockBatchRepository">出库批次仓储</param>
    /// <param name="currentUser">当前用户</param>
    public CancelLeaveStockBatchCommandHandler(ILeaveStockBatchRepository leaveStockBatchRepository, ICurrentUser currentUser)
    {
        _leaveStockBatchRepository = leaveStockBatchRepository;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.LeaveStockBatch, "command.Id")]
    public async Task HandleAsync(CancelLeaveStockBatchCommand command, CancellationToken cancellationToken)
    {
        LeaveStockBatch model = await _leaveStockBatchRepository.FindAsync(command.Id, cancellationToken) ?? throw new UserFriendlyException($"出库批次:{command.Id}不存在!");
        model.Cancel(_currentUser.GetId(), _currentUser.Name ?? string.Empty, command.Remark);
        await _leaveStockBatchRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
