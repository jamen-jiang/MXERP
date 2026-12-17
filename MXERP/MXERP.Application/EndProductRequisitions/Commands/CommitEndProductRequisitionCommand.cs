using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.EndProductRequisitions;
using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.EndProductRequisitions.Commands;

/// <summary>
/// 提交成品备货申请
/// </summary>
public sealed class CommitEndProductRequisitionCommand : ICommand
{
    public CommitEndProductRequisitionCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 成品备货申请Id
    /// </summary>
    public long Id { get; private set; }
}
/// <summary>
/// 提交成品备货申请处理器
/// </summary>
[TransientService]
public sealed class CommitEndProductRequisitionCommandHandler : ICommandHandler<CommitEndProductRequisitionCommand>
{
    private readonly IEndProductRequisitionRepository _repository;

    public CommitEndProductRequisitionCommandHandler(IEndProductRequisitionRepository repository)
    {
        _repository = repository;
    }

    [DistributedLock(EntityConst.EndProductRequisition, "command.Id")]
    public async Task HandleAsync(CommitEndProductRequisitionCommand command, CancellationToken cancellationToken)
    {
        EndProductRequisition model = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"成品备货申请:{command.Id}不存在!");
        model.Commit();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
