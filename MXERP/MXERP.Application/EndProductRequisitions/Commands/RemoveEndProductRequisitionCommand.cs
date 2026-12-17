using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.EndProductRequisitions;
using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.EndProductRequisitions.Commands;

/// <summary>
/// 删除成品备货申请
/// </summary>
public sealed class RemoveEndProductRequisitionCommand : ICommand
{
    public RemoveEndProductRequisitionCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 成品备货申请Id
    /// </summary>
    public long Id { get; private set; }
}
/// <summary>
/// 删除成品备货申请处理器
/// </summary>
[TransientService]
public sealed class RemoveEndProductRequisitionCommandHandler : ICommandHandler<RemoveEndProductRequisitionCommand>
{
    private readonly IEndProductRequisitionRepository _repository;

    public RemoveEndProductRequisitionCommandHandler(IEndProductRequisitionRepository repository)
    {
        _repository = repository;
    }

    [DistributedLock(EntityConst.EndProductRequisition, "command.Id")]
    public async Task HandleAsync(RemoveEndProductRequisitionCommand command, CancellationToken cancellationToken)
    {
        EndProductRequisition model = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"成品备货申请:{command.Id}不存在!");
        if (model.Status != nameof(EndProductRequisitionStatusEnum.Pending))
        {
            throw new UserFriendlyException("只有待提交的成品备货申请才能删除!");
        }

        await _repository.DeleteAsync(model, autoSave: true, cancellationToken);
    }
}
