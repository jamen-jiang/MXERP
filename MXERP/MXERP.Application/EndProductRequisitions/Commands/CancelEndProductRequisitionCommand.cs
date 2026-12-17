using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.EndProductRequisitions;
using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.EndProductRequisitions.Commands;

/// <summary>
/// 取消成品备货申请
/// </summary>
public sealed class CancelEndProductRequisitionCommand : ICommand
{
    public CancelEndProductRequisitionCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 成品备货申请Id
    /// </summary>
    public long Id { get; private set; }
}
/// <summary>
/// 取消成品备货申请处理器
/// </summary>
[TransientService]
public sealed class CancelEndProductRequisitionCommandHandler : ICommandHandler<CancelEndProductRequisitionCommand>
{
    private readonly IEndProductRequisitionRepository _repository;

    public CancelEndProductRequisitionCommandHandler(IEndProductRequisitionRepository repository)
    {
        _repository = repository;
    }

    [DistributedLock(EntityConst.EndProductRequisition, "command.Id")]
    public async Task HandleAsync(CancelEndProductRequisitionCommand command, CancellationToken cancellationToken)
    {
        EndProductRequisition model = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"成品备货申请:{command.Id}不存在!");
        model.Cancel();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
